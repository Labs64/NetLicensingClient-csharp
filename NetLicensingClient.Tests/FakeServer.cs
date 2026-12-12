using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NetLicensingClient.Tests;

public record Recorded(string Method, string PathAndQuery, string Body, string? Authorization, string? Accept, string? UserAgent);

/// <summary>Local HTTP server that records requests and replies with a canned response.</summary>
public sealed class FakeServer : IDisposable
{
    private readonly HttpListener listener;

    public List<Recorded> Requests { get; } = new();
    public int Status { get; set; } = 200;
    public string Response { get; set; } = Xml("");
    public TimeSpan Delay { get; set; }
    /// <summary>Send the response without Content-Length, as some proxies do.</summary>
    public bool Chunked { get; set; }
    /// <summary>Challenge requests without credentials, as the real API does.</summary>
    public bool RequireAuth { get; set; } = true;
    public string BaseUrl { get; }
    public Recorded Last => Requests[^1];

    public FakeServer()
    {
        (listener, var port) = Listen();
        BaseUrl = $"http://localhost:{port}/core/v2/rest";
        _ = Task.Run(Serve);
    }

    // HttpListener cannot bind to port 0, and the port found free can be taken before it starts: try another one.
    private static (HttpListener, int) Listen()
    {
        for (var attempt = 1; ; attempt++)
        {
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            var port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();

            var candidate = new HttpListener();
            candidate.Prefixes.Add($"http://localhost:{port}/");
            try
            {
                candidate.Start();
                return (candidate, port);
            }
            catch (HttpListenerException) when (attempt < 10)
            {
                candidate.Close();
            }
        }
    }

    public Context Context() => new()
    {
        baseUrl = BaseUrl,
        username = "demo",
        password = "secret",
        securityMode = SecurityMode.BASIC_AUTHENTICATION
    };

    public static string Xml(string items, string infos = "") =>
        "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
        "<ns2:netlicensing xmlns:ns2=\"http://netlicensing.labs64.com/schema/context\" ttl=\"2030-01-02T03:04:05Z\">" +
        $"<ns2:infos>{infos}</ns2:infos><ns2:items>{items}</ns2:items></ns2:netlicensing>";

    public static string Item(string type, params (string Name, string Value)[] properties) =>
        $"<ns2:item type=\"{type}\">" +
        string.Concat(properties.Select(p => $"<ns2:property name=\"{p.Name}\">{p.Value}</ns2:property>")) +
        "</ns2:item>";

    private async Task Serve()
    {
        while (listener.IsListening)
        {
            try
            {
                var http = await listener.GetContextAsync();
                using var reader = new StreamReader(http.Request.InputStream, Encoding.UTF8);
                var body = await reader.ReadToEndAsync();
                Requests.Add(new Recorded(http.Request.HttpMethod, http.Request.RawUrl!, body,
                    http.Request.Headers["Authorization"], http.Request.Headers["Accept"], http.Request.UserAgent));
                if (RequireAuth && http.Request.Headers["Authorization"] == null)
                {
                    http.Response.StatusCode = 401;
                    http.Response.AddHeader("WWW-Authenticate", "Basic realm=\"NetLicensing\"");
                    http.Response.ContentLength64 = 0;
                    http.Response.Close();
                    continue;
                }
                if (Delay > TimeSpan.Zero) await Task.Delay(Delay);

                http.Response.StatusCode = Status;
                if (Status != 204)
                {
                    var bytes = Encoding.UTF8.GetBytes(Response);
                    http.Response.ContentType = "application/xml";
                    if (Chunked)
                        http.Response.SendChunked = true;
                    else
                        http.Response.ContentLength64 = bytes.Length;
                    await http.Response.OutputStream.WriteAsync(bytes);
                }
                http.Response.Close();
            }
            catch (Exception e) when (e is HttpListenerException or ObjectDisposedException or IOException or InvalidOperationException)
            {
            }
        }
    }

    public void Dispose() => listener.Close();
}
