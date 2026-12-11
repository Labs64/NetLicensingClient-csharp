using System.Net;
using System.Net.Sockets;
using System.Text;
using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

public sealed class ReviewFindingsTests : IDisposable
{
    private readonly FakeServer server = new();

    public void Dispose() => server.Dispose();

    /// <summary>Answers one request with headers and the start of a body, then closes or stalls.</summary>
    private static Context BrokenBody(TimeSpan stall)
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        _ = Task.Run(async () =>
        {
            using var client = await listener.AcceptTcpClientAsync();
            var stream = client.GetStream();
            _ = await stream.ReadAsync(new byte[4096]);
            await stream.WriteAsync(Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: 100\r\n\r\nshort"));
            await Task.Delay(stall);
            client.Close();
            listener.Stop();
        });
        return new Context { baseUrl = $"http://localhost:{port}", securityMode = SecurityMode.ANONYMOUS_IDENTIFICATION };
    }

    [Fact]
    public void A_cut_response_body_throws_NetLicensingException()
    {
        Assert.Throws<NetLicensingException>(() => ProductService.get(BrokenBody(TimeSpan.Zero), "P1"));
    }

    [Fact]
    public void The_timeout_applies_to_the_response_body()
    {
        var started = DateTime.UtcNow;

        Assert.Throws<NetLicensingException>(
            () => ValidationService.validate(BrokenBody(TimeSpan.FromSeconds(8)), "L1", new ValidationParameters(), 500));

        Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Numbers_cannot_change_the_request_path()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Licensee", ("number", "x")));

        LicenseeService.get(server.Context(), "victim?x=#/..");
        Assert.EndsWith("/licensee/victim%3Fx%3D%23%2F..", server.Last.PathAndQuery);

        await LicenseeService.getAsync(server.Context(), "a/b");
        Assert.EndsWith("/licensee/a%2Fb", server.Last.PathAndQuery);

        ValidationService.validate(server.Context(), "victim#", new ValidationParameters());
        Assert.EndsWith("/licensee/victim%23/validate", server.Last.PathAndQuery);
    }

    [Theory]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData(null)]
    public void Empty_and_dot_numbers_are_refused(string? number)
    {
        Assert.Throws<NetLicensingException>(() => ProductService.delete(server.Context(), number!, true));
        Assert.Empty(server.Requests);
    }

    [Fact]
    public async Task Validation_parameters_may_be_null()
    {
        ValidationService.validate(server.Context(), "L1", null!);
        await ValidationService.validateAsync(server.Context(), "L1", null!);

        Assert.Equal("", server.Last.Body);
    }

    [Fact]
    public void A_licensee_property_set_twice_keeps_the_last_value()
    {
        var parameters = new ValidationParameters();
        parameters.setLicenseeName("first");
        parameters.setLicenseeName("second");
        parameters.put("M1", "key", "first");
        parameters.put("M1", "key", "second");

        Assert.Equal("second", parameters.getLicenseeName());
        Assert.Equal("second", parameters.getProductModuleValidationParameters("M1")["key"]);
    }

    [Fact]
    public void A_licensee_property_that_collides_with_a_parameter_throws_NetLicensingException()
    {
        var parameters = new ValidationParameters();
        parameters.setProductNumber("P1");
        parameters.setLicenseeProperty("productNumber", "P2");

        Assert.Throws<NetLicensingException>(() => ValidationService.validate(server.Context(), "L1", parameters));
    }

    [Fact]
    public void Fetched_tokens_have_their_type()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Token", ("number", "T1"), ("tokenType", "SHOP")));

        var token = TokenService.get(server.Context(), "T1");

        Assert.Equal("SHOP", token.tokenType);
        Assert.Equal("SHOP", token.tokenProperties["tokenType"]);
    }

    [Fact]
    public void Shop_url_values_are_encoded()
    {
        var context = new Context { vendorNumber = "V&1" };

        Assert.EndsWith("?vendorNumber=V%261&licenseeNumber=A%2BB%26C", context.getShopURL("A+B&C"));
    }
}
