using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NetLicensingClient.RestController
{
    static partial class NetLicensingAPI
    {
        private const String XML = "application/xml";

        // One shared instance: HttpClient is thread safe and pools connections.
        // Credentials are set per request, so different contexts never share them.
        private static readonly HttpClient httpClient = createHttpClient();

        private static HttpClient createHttpClient()
        {
#if NET
            var handler = new SocketsHttpHandler
            {
                UseCookies = false,
                PooledConnectionLifetime = TimeSpan.FromMinutes(2) // pick up DNS changes
            };
#else
            var handler = new HttpClientHandler { UseCookies = false };
#endif
            // Timeouts are applied per request.
            return new HttpClient(handler) { Timeout = Timeout.InfiniteTimeSpan };
        }

        private sealed class RawResponse
        {
            public HttpStatusCode status;
            public String reason;
            public byte[] body;
        }

        public static async Task<netlicensing> requestAsync(Context context, Method method, String path, Dictionary<String, String> parameters, CancellationToken cancellationToken, int timeoutInMilliseconds = 100000)
        {
            RawResponse response = await sendAsync(context, method, path, parameters, XML, cancellationToken, timeoutInMilliseconds).ConfigureAwait(false);
            switch (response.status)
            {
                case HttpStatusCode.OK:
                    using (var stream = new MemoryStream(response.body))
                    {
                        return readResponse(context, stream);
                    }
                case HttpStatusCode.NoContent:
                    return null;
                default:
                    throw new NetLicensingException(String.Format("Got unsupported response result code {0}: '{1}'", response.status, response.reason));
            }
        }

        /// <summary>Returns a NetLicensing response as XML text, after checking its signature like <see cref="requestAsync"/>.</summary>
        public static async Task<String> requestXmlAsync(Context context, Method method, String path, Dictionary<String, String> parameters, CancellationToken cancellationToken, int timeoutInMilliseconds = 100000)
        {
            RawResponse response = await sendAsync(context, method, path, parameters, XML, cancellationToken, timeoutInMilliseconds).ConfigureAwait(false);
            using (var stream = new MemoryStream(response.body))
            {
                readResponse(context, stream);
            }
            return Encoding.UTF8.GetString(response.body).TrimStart('\uFEFF');
        }

        /// <summary>Blocking version of <see cref="requestXmlAsync"/>.</summary>
        public static String requestXml(Context context, Method method, String path, Dictionary<String, String> parameters, int timeoutInMilliseconds = 100000)
        {
            return Task.Run(() => requestXmlAsync(context, method, path, parameters, CancellationToken.None, timeoutInMilliseconds)).GetAwaiter().GetResult();
        }

        /// <summary>Sends a request whose successful response is not a NetLicensing document, for example HTML.</summary>
        public static async Task<String> requestTextAsync(Context context, String path, Dictionary<String, String> parameters, String accept, CancellationToken cancellationToken, int timeoutInMilliseconds = 100000)
        {
            RawResponse response = await sendAsync(context, Method.GET, path, parameters, accept, cancellationToken, timeoutInMilliseconds).ConfigureAwait(false);
            return Encoding.UTF8.GetString(response.body);
        }

        /// <summary>Blocking version of <see cref="requestTextAsync"/>.</summary>
        public static String requestText(Context context, String path, Dictionary<String, String> parameters, String accept, int timeoutInMilliseconds = 100000)
        {
            // Task.Run keeps this safe in environments with a synchronization context.
            return Task.Run(() => requestTextAsync(context, path, parameters, accept, CancellationToken.None, timeoutInMilliseconds)).GetAwaiter().GetResult();
        }

        /// <summary>Sends the request and returns any successful response; throws <see cref="NetLicensingException"/> otherwise.</summary>
        private static async Task<RawResponse> sendAsync(Context context, Method method, String path, Dictionary<String, String> parameters, String accept, CancellationToken cancellationToken, int timeoutInMilliseconds)
        {
            if (timeoutInMilliseconds <= 0)
            {
                throw new NetLicensingException($"Illegal timeout value: {timeoutInMilliseconds}");
            }

            using (var request = createRequest(context, method, path, buildPayload(parameters), accept))
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken))
            {
                timeout.CancelAfter(timeoutInMilliseconds);
                try
                {
                    using (var response = await httpClient.SendAsync(request, timeout.Token).ConfigureAwait(false))
                    {
                        var body = await response.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                        if (!response.IsSuccessStatusCode)
                        {
                            var cause = new HttpRequestException(String.Format("Response status code does not indicate success: {0} ({1}).", (int)response.StatusCode, response.ReasonPhrase)
#if NET
                                , null, response.StatusCode
#endif
                                );
                            throw buildError(body, (int)response.StatusCode, response.ReasonPhrase, cause);
                        }
                        return new RawResponse { status = response.StatusCode, reason = response.ReasonPhrase, body = body };
                    }
                }
                catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
                {
                    throw new NetLicensingException("Request to the NetLicensingAPI timed out", new TimeoutException(ex.Message, ex));
                }
                catch (HttpRequestException ex)
                {
                    throw new NetLicensingException("Request to the NetLicensingAPI failed: " + ex.Message, ex);
                }
            }
        }

        private static HttpRequestMessage createRequest(Context context, Method method, String path, String payload, String accept)
        {
            var url = context.baseUrl + "/" + path;
            if (method != Method.POST && payload.Length > 0)
            {
                url += "?" + payload;
            }

            var request = new HttpRequestMessage(new HttpMethod(method.ToString()), url);
            request.Headers.TryAddWithoutValidation("User-Agent", userAgent());
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(accept));
            // See the mod_proxy_ajp workaround in the synchronous request.
            request.Headers.ExpectContinue = false;

            if (method == Method.POST)
            {
                request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(payload));
                request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
            }

            switch (context.securityMode)
            {
                case SecurityMode.BASIC_AUTHENTICATION:
                    request.Headers.Authorization = basicAuthentication(context.username, context.password);
                    break;
                case SecurityMode.APIKEY_IDENTIFICATION:
                    request.Headers.Authorization = basicAuthentication(Entities.Constants.APIKEY_USER, context.apiKey);
                    break;
                case SecurityMode.ANONYMOUS_IDENTIFICATION:
                    break;
                default:
                    throw new Exceptions.RestException("Unknown security mode");
            }
            return request;
        }

        private static AuthenticationHeaderValue basicAuthentication(String user, String password)
        {
            return new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(user + ":" + password)));
        }
    }
}
