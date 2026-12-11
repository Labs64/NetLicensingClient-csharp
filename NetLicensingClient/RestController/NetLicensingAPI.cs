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

        private const String XML = "application/xml";

        public static netlicensing request(Context context, Method method, String path, Dictionary<String, String> parameters, int timeoutInMilliseconds = 100000)
        {
            return parseResponse(context, path, send(context, method, path, parameters, XML, timeoutInMilliseconds));
        }

        /// <summary>Returns a NetLicensing response as XML text, after the same checks as <see cref="request"/>.</summary>
        public static String requestXml(Context context, Method method, String path, Dictionary<String, String> parameters, int timeoutInMilliseconds = 100000)
        {
            return xmlText(context, path, send(context, method, path, parameters, XML, timeoutInMilliseconds));
        }

        /// <summary>Sends a GET request whose successful response is not a NetLicensing document, for example HTML.</summary>
        public static String requestText(Context context, String path, Dictionary<String, String> parameters, String accept, int timeoutInMilliseconds = 100000)
        {
            return Encoding.UTF8.GetString(send(context, Method.GET, path, parameters, accept, timeoutInMilliseconds).body);
        }

        /// <summary>Sends the request and returns any successful response; throws <see cref="NetLicensingException"/> otherwise.</summary>
        private static RawResponse send(Context context, Method method, String path, Dictionary<String, String> parameters, String accept, int timeoutInMilliseconds)
        {
            if (timeoutInMilliseconds <= 0)
            {
                throw new NetLicensingException($"Illegal timeout value: {timeoutInMilliseconds}");
            }

            String payload = buildPayload(parameters);
            String url = context.baseUrl + "/" + path;
            if (method != Method.POST && payload.Length > 0)
            {
                url += "?" + payload;
            }

            HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
            request.UserAgent = userAgent();
            // Workaround of the mod_proxy_ajp problem.
            // mod_proxy_ajp has problem processing HTTP/1.1 POST request with delayed payload transmission (Expect: 100 Continue), causes 500 Server Error in AJP module.
            // Resources on the topic:
            // https://haacked.com/archive/2004/05/15/http-web-request-expect-100-continue.aspx
            // https://stackoverflow.com/questions/3889574/apache-and-mod-proxy-not-handling-http-100-continue-from-client-http-417
            // https://issues.apache.org/bugzilla/show_bug.cgi?id=46709
            // https://issues.apache.org/bugzilla/show_bug.cgi?id=47087
            // Set on this connection only: the static ServicePointManager setting would change the whole application.
            request.ServicePoint.Expect100Continue = false;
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
            request.Accept = accept;
            request.SendChunked = false;
            request.Timeout = timeoutInMilliseconds;
            // Timeout does not cover reading the response body; this does, per read.
            request.ReadWriteTimeout = timeoutInMilliseconds;

            try
            {
                if (method == Method.POST)
                {
                    byte[] body = Encoding.UTF8.GetBytes(payload);
                    request.ContentLength = body.Length;
                    using (Stream requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(body, 0, body.Length);
                    }
                }

                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    return new RawResponse { status = response.StatusCode, reason = response.StatusDescription, body = readBody(response) };
                }
            }
            catch (WebException ex)
            {
                using (HttpWebResponse response = ex.Response as HttpWebResponse)
                {
                    if (response == null)
                    {
                        throw buildError(null, null, null, ex);
                    }
                    byte[] errorBody = null;
                    try
                    {
                        errorBody = readBody(response);
                    }
                    catch (Exception readError) when (readError is IOException || readError is WebException)
                    {
                        // The status alone still describes the failure
                    }
                    throw buildError(errorBody, (int)response.StatusCode, response.StatusDescription, ex);
                }
            }
            catch (IOException ex)
            {
                // The connection broke or timed out while the body was sent or read
                throw buildError(null, null, null, new WebException(ex.Message, ex));
            }
        }

        /// <summary>Reads the whole body. Content-Length is not used: chunked responses have none.</summary>
        private static byte[] readBody(HttpWebResponse response)
        {
            using (Stream stream = response.GetResponseStream())
            using (var buffer = new MemoryStream())
            {
                stream.CopyTo(buffer);
                return buffer.ToArray();
            }
        }

        /// <summary>Converts a successful response into the NetLicensing document; 204 gives null.</summary>
        private static netlicensing parseResponse(Context context, String path, RawResponse response)
        {
            switch (response.status)
            {
                case HttpStatusCode.OK:
                    return readResponse(context, path, response.body);
                case HttpStatusCode.NoContent:
                    return null;
                default:
                    throw unexpectedStatus(response);
            }
        }

        /// <summary>Checks a successful response like <see cref="parseResponse"/> and returns it as XML text.</summary>
        private static String xmlText(Context context, String path, RawResponse response)
        {
            if (response.status != HttpStatusCode.OK)
            {
                throw unexpectedStatus(response);
            }
            readResponse(context, path, response.body);
            return Encoding.UTF8.GetString(response.body).TrimStart('\uFEFF');
        }

        private static NetLicensingException unexpectedStatus(RawResponse response)
        {
            return new NetLicensingException(String.Format("Got unsupported response result code {0}: '{1}'", (int)response.status, response.reason))
            {
                statusCode = (int)response.status
            };
        }

        private sealed class RawResponse
        {
            public HttpStatusCode status;
            public String reason;
            public byte[] body;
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

        /// <summary>
        /// Deserializes a successful response. NetLicensing signs only validation responses, so only those are checked,
        /// and only if the context has a public key and an API key.
        /// </summary>
        private static netlicensing readResponse(Context context, String path, byte[] body)
        {
            String text = Encoding.UTF8.GetString(body).TrimStart('\uFEFF');
            netlicensing payload = parse(text);
            if (isValidation(path) && !string.IsNullOrEmpty(context.publicKey) && !string.IsNullOrEmpty(context.apiKey))
            {
                verifySignature(text, context.publicKey);
            }
            return payload;
        }

        private static bool isValidation(String path)
        {
            return path.EndsWith("/" + Constants.Licensee.ENDPOINT_PATH_VALIDATE, StringComparison.Ordinal);
        }

        /// <summary>Deserializes a NetLicensing document; anything else throws <see cref="NetLicensingException"/>.</summary>
        internal static netlicensing parse(String xml)
        {
            try
            {
                return deserialize(new MemoryStream(Encoding.UTF8.GetBytes(xml)));
            }
            catch (InvalidOperationException ex)
            {
                String start = xml.Length > 200 ? xml.Substring(0, 200) + "..." : xml;
                throw new NetLicensingException("The response is not a NetLicensing document: " + start, ex);
            }
        }

        /// <summary>Throws <see cref="NetLicensingException"/> unless the XML carries one valid signature for the key.</summary>
        internal static void verifySignature(String xml, String publicKey)
        {
            bool valid;
            try
            {
                valid = SignatureUtils.check(xml, publicKey);
            }
            catch (Exception ex)
            {
                // Missing or repeated signature, malformed XML, or a public key that cannot be read
                throw new NetLicensingException("XML signature could not be verified: " + ex.Message, ex);
            }
            if (!valid)
            {
                throw new NetLicensingException("XML signature could not be verified");
            }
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
