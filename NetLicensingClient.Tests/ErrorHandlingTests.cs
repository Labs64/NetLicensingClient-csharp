using System.Net;
using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

/// <summary>Every failure reaches the caller as NetLicensingException, with the same details on both transports.</summary>
public sealed class ErrorHandlingTests : IDisposable
{
    private const string Html = "<html><body>Gateway login</body></html>";

    private readonly FakeServer server = new();

    public void Dispose() => server.Dispose();

    private static string Fixture(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));

    /// <summary>A context that checks signatures: API key identification with a public key.</summary>
    private Context SigningContext(string publicKeyFile = "rsa_public.pem")
    {
        var context = server.Context();
        context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
        context.apiKey = "key-123";
        context.publicKey = Fixture(publicKeyFile);
        return context;
    }

    [Fact]
    public async Task Successful_response_that_is_not_NetLicensing_xml_throws_NetLicensingException()
    {
        server.Response = Html;

        var sync = Assert.Throws<NetLicensingException>(() => ProductService.get(server.Context(), "P1"));
        var async = await Assert.ThrowsAsync<NetLicensingException>(() => ProductService.getAsync(server.Context(), "P1"));

        Assert.IsType<InvalidOperationException>(sync.InnerException);
        Assert.IsType<InvalidOperationException>(async.InnerException);
        Assert.Contains("Gateway login", sync.Message);
    }

    [Fact]
    public async Task Unsigned_responses_of_other_operations_are_accepted_with_a_public_key_set()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Token", ("number", "T1"), ("tokenType", "SHOP")));
        var token = new Token { tokenType = Constants.Token.TYPE_SHOP };

        Assert.Equal("T1", TokenService.create(SigningContext(), token).number);
        Assert.Equal("T1", (await TokenService.createAsync(SigningContext(), token)).number);
    }

    [Fact]
    public async Task Unsigned_validation_response_throws_NetLicensingException()
    {
        server.Response = FakeServer.Xml("");

        var sync = Assert.Throws<NetLicensingException>(() => ValidationService.validate(SigningContext(), "L1", new ValidationParameters()));
        var async = await Assert.ThrowsAsync<NetLicensingException>(() => ValidationService.validateAsync(SigningContext(), "L1", new ValidationParameters()));

        Assert.IsAssignableFrom<System.Security.Cryptography.CryptographicException>(sync.InnerException);
        Assert.IsAssignableFrom<System.Security.Cryptography.CryptographicException>(async.InnerException);
    }

    [Fact]
    public void Validation_with_an_unreadable_public_key_throws_NetLicensingException()
    {
        server.Response = Fixture("Isb-DEMO.xml");
        var context = SigningContext();
        context.publicKey = "not a key";

        Assert.Throws<NetLicensingException>(() => ValidationService.validate(context, "L1", new ValidationParameters()));
    }

    [Fact]
    public async Task Validation_file_request_without_content_throws_NetLicensingException()
    {
        server.Status = 204;

        Assert.Throws<NetLicensingException>(() => ValidationService.retrieveValidationFile(server.Context(), "L1", new ValidationParameters()));
        await Assert.ThrowsAsync<NetLicensingException>(() => ValidationService.retrieveValidationFileAsync(server.Context(), "L1", new ValidationParameters()));
    }

    [Fact]
    public void Blocking_call_reads_the_error_id_of_a_response_without_content_length()
    {
        server.Chunked = true;
        server.Status = 400;
        server.Response = FakeServer.Xml("", "<ns2:info id=\"NotFoundException\" type=\"error\">Requested licensee does not exist</ns2:info>");

        var error = Assert.Throws<NetLicensingException>(() => LicenseeService.get(server.Context(), "L1"));

        Assert.Equal("NotFoundException", error.errorId);
        Assert.Contains("Requested licensee does not exist", error.Message);
    }

    [Fact]
    public void Blocking_text_and_xml_calls_use_the_same_transport_as_the_other_blocking_calls()
    {
        var context = server.Context();
        server.Dispose(); // nothing listens any more

        var table = Assert.Throws<NetLicensingException>(() => LicensingModelService.renderPricingTable(context, "M1"));
        var file = Assert.Throws<NetLicensingException>(() => ValidationService.retrieveValidationFile(context, "L1", new ValidationParameters()));

        Assert.IsType<WebException>(table.InnerException);
        Assert.IsType<WebException>(file.InnerException);
    }
}
