using System;
using System.Collections.Generic;
using System.Net;
using System.IO;
using System.Xml.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using NetLicensingClient.Entities;
using NetLicensingClient.Exceptions;
using NetLicensingClient.Utils;

namespace NetLicensingClient.RestController
{
    static partial class NetLicensingAPI
    {
        public enum Method { GET, POST, DELETE };

        public static netlicensing request(Context context, Method method, String path, Dictionary<String, String> parameters, int timeoutInMilliseconds = 100000)
        {
            if (timeoutInMilliseconds <= 0)
            {
                throw new NetLicensingException($"Illegal timeout value: {timeoutInMilliseconds}");
            }

            #region HTTP request preparation
            // Workaround of the mod_proxy_ajp problem.
            // mod_proxy_ajp has problem processing HTTP/1.1 POST request with delayed payload transmission (Expect: 100 Continue), causes 500 Server Error in AJP module.
            // Resources on the topic:
            // https://haacked.com/archive/2004/05/15/http-web-request-expect-100-continue.aspx
            // https://stackoverflow.com/questions/3889574/apache-and-mod-proxy-not-handling-http-100-continue-from-client-http-417
            // https://issues.apache.org/bugzilla/show_bug.cgi?id=46709
            // https://issues.apache.org/bugzilla/show_bug.cgi?id=47087
            ServicePointManager.Expect100Continue = false;

            String requestPayload = buildPayload(parameters);
            String urlParam = "";
            String requestBody = null;
            if (requestPayload.Length > 0)
            {
                switch (method)
                {
                    case Method.GET:
                    case Method.DELETE:
                        urlParam = "?" + requestPayload;
                        break;
                    case Method.POST:
                        requestBody = requestPayload;
                        break;
                }
            }

            HttpWebRequest request = WebRequest.Create(context.baseUrl + "/" + path + urlParam) as HttpWebRequest;
            request.UserAgent = userAgent();

            switch (method)
            {
                case Method.GET: request.Method = "GET"; break;
                case Method.POST:
                    request.Method = "POST";
                    request.ContentType = "application/x-www-form-urlencoded";
                    break;
                case Method.DELETE: request.Method = "DELETE"; break;
                default:
                    throw new RestException("Invalid request type:" + method + ", allowed requests types: GET, POST, DELETE");
            }
            switch (context.securityMode)
            {
                case SecurityMode.BASIC_AUTHENTICATION:
                    request.Credentials = new NetworkCredential(context.username, context.password);
                    break;
                case SecurityMode.APIKEY_IDENTIFICATION:
                    request.Credentials = new NetworkCredential(Constants.APIKEY_USER, context.apiKey);
                    break;
                case SecurityMode.ANONYMOUS_IDENTIFICATION:
                    break;
                default:
                    throw new RestException("Unknown security mode");
            }
            request.PreAuthenticate = true;
            request.Accept = "application/xml";
            request.SendChunked = false;
            request.Timeout = timeoutInMilliseconds;
            if (requestBody != null)
            {
                byte[] byteArray = Encoding.UTF8.GetBytes(requestBody);
                request.ContentLength = byteArray.Length;

                Stream dataStream = request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
            }
            #endregion

            netlicensing responsePayload = null;
            try
            {
                #region HTTP response parsing
                using (HttpWebResponse response = (request as HttpWebRequest).GetResponse() as HttpWebResponse)
                {
                    HttpStatusCode statusCode = response.StatusCode;
                    switch (statusCode)
                    {
                        case HttpStatusCode.OK:
                            // GetReponseStream() creates a connected stream that can't be read twice due to
                            // missing Seek() method. Therefore, copy responseStream to MemoryStream which
                            // can be used for deserializing XML data as well as verification of signature.
                            var responseStream = response.GetResponseStream();
                            //responsePayload = deserialize(response.GetResponseStream());
                            var memoryStream = new MemoryStream();
                            responseStream.CopyTo(memoryStream);
                            //responsePayload = deserialize(responseStream);
                            responsePayload = readResponse(context, memoryStream);
                            memoryStream.Dispose();
                            responseStream.Dispose();
                            break;
                        case HttpStatusCode.NoContent:
                            break;
                        default:
                            throw new NetLicensingException(String.Format("Got unsupported response result code {0}: '{1}'", response.StatusCode, response.StatusDescription));
                    }
                    response.Close();
                }
                #endregion
            }
            catch (WebException ex)
            {
                #region HTTP and NetLicensing errors conversion to Exception
                byte[] errorBody = null;
                int? statusCode = null;
                String reason = null;
                using (HttpWebResponse response = ex.Response as HttpWebResponse)
                {
                    if (response != null)
                    {
                        statusCode = (int)response.StatusCode;
                        reason = response.StatusDescription;
                        if (response.ContentLength > 0)
                        {
                            var buffer = new MemoryStream();
                            response.GetResponseStream().CopyTo(buffer);
                            errorBody = buffer.ToArray();
                        }
                        response.Close();
                    }
                }
                throw buildError(errorBody, statusCode, reason, ex);
                #endregion
            }
            return responsePayload;
        }

        private static String buildPayload(Dictionary<String, String> parameters)
        {
            StringBuilder payload = new StringBuilder();
            if (parameters != null)
            {
                foreach (KeyValuePair<String, String> param in parameters)
                {
                    if (payload.Length > 0)
                    {
                        payload.Append("&");
                    }

                    payload.Append(WebUtility.UrlEncode(Regex.Replace(param.Key, "discount[[0-9]+]", "discount")));
                    payload.Append("=");
                    payload.Append(WebUtility.UrlEncode(param.Value));
                }
            }
            return payload.ToString();
        }

        private static String userAgent()
        {
            return "NetLicensing/C# " + Constants.NETLICENSING_VERSION + "/" + System.Environment.Version + " (https://netlicensing.io)";
        }

        /// <summary>Deserializes a successful response and verifies its signature if a public key is configured.</summary>
        private static netlicensing readResponse(Context context, MemoryStream body)
        {
            body.Position = 0;
            netlicensing payload = deserialize(body);

            if (!string.IsNullOrEmpty(context.publicKey) && !string.IsNullOrEmpty(context.apiKey))
            {
                var responseString = Encoding.UTF8.GetString(body.ToArray()).TrimStart('\uFEFF');
                if (!SignatureUtils.check(responseString, context.publicKey))
                {
                    throw new NetLicensingException("XML signature could not be verified");
                }
            }
            return payload;
        }

        /// <summary>Converts an unsuccessful response into an exception that carries the NetLicensing error details.</summary>
        internal static NetLicensingException buildError(byte[] body, int? statusCode, String reason, Exception cause)
        {
            StringBuilder messages = new StringBuilder();
            messages.AppendLine("Bad request to the NetLicensingAPI:");
            String errorId = null;
            bool described = false;
            if (body != null && body.Length > 0)
            {
                try
                {
                    netlicensing payload = deserialize(new MemoryStream(body));
                    foreach (info i in payload.infos ?? new info[0])
                    {
                        if (errorId == null && i.type == info_enum.error)
                        {
                            errorId = i.id;
                        }
                        messages.AppendLine(i.Value);
                        described = true;
                    }
                }
                catch (Exception)
                {
                    // Not necessarily formatted as NetLicensing, e.g. an error page of a proxy
                    messages.AppendLine(Encoding.UTF8.GetString(body));
                    described = true;
                }
            }
            if (!described)
            {
                messages.AppendLine(statusCode.HasValue ? ("HTTP " + statusCode + " " + reason).TrimEnd() : cause?.Message);
            }
            return new NetLicensingException(messages.ToString(), cause) { statusCode = statusCode, errorId = errorId };
        }

        private static netlicensing deserialize(Stream responseStream)
        {
            XmlSerializer NetLicensingSerializer = new XmlSerializer(typeof(netlicensing));
            return NetLicensingSerializer.Deserialize(responseStream) as netlicensing;
        }
    }

}
