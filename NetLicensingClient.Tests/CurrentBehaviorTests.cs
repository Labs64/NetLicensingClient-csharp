using System.Net;
using System.Text;
using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

/// <summary>Pins the behaviour of the original static API so that modernization cannot silently change it.</summary>
public sealed class CurrentBehaviorTests : IDisposable
{
    private readonly FakeServer server = new();

    public void Dispose() => server.Dispose();

    private static string Fixture(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", name));

    private static string Basic(string user, string password) =>
        "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{password}"));

    [Fact]
    public void Get_sends_basic_auth_and_parses_entity_with_custom_properties()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Licensee",
            ("number", "L1"), ("active", "true"), ("productNumber", "P1"), ("color", "blue")));

        var licensee = LicenseeService.get(server.Context(), "L1");

        Assert.Equal("L1", licensee.number);
        Assert.True(licensee.active);
        Assert.Equal("P1", licensee.productNumber);
        Assert.Equal("blue", licensee.licenseeProperties["color"]);
        Assert.Equal("GET", server.Last.Method);
        Assert.Equal("/core/v2/rest/licensee/L1", server.Last.PathAndQuery);
        Assert.Equal(Basic("demo", "secret"), server.Last.Authorization);
        Assert.Equal("application/xml", server.Last.Accept);
        Assert.StartsWith("NetLicensing/C# ", server.Last.UserAgent);
    }

    [Fact]
    public void Api_key_is_sent_as_password_of_apiKey_user()
    {
        server.Response = FakeServer.Xml("");
        var context = server.Context();
        context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
        context.apiKey = "key-123";

        ProductService.list(context, null);

        Assert.Equal(Basic("apiKey", "key-123"), server.Last.Authorization);
    }

    [Fact]
    public void List_puts_encoded_filter_into_query()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Product", ("number", "P1"), ("name", "One")) +
                                         FakeServer.Item("Product", ("number", "P2"), ("name", "Two")));

        var products = ProductService.list(server.Context(), "active=true");

        Assert.Equal(new[] { "One", "Two" }, products.Select(p => p.name));
        Assert.Equal("/core/v2/rest/product?filter=active%3Dtrue", server.Last.PathAndQuery);
    }

    [Fact]
    public void Create_posts_form_encoded_body_with_discounts()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Product", ("number", "P1"), ("name", "A &amp; B")));
        var product = new Product { number = "P1", name = "A & B" };
        product.setProductDiscounts(new List<ProductDiscount>
        {
            new ProductDiscount().setTotalPrice(10m).setCurrency("EUR").setAmountPercent(5),
            new ProductDiscount().setTotalPrice(20m).setCurrency("EUR").setAmountFix(2m)
        });

        ProductService.create(server.Context(), product);

        Assert.Equal("POST", server.Last.Method);
        Assert.Equal("number=P1&name=A+%26+B&discount=10.00%3BEUR%3B5%25&discount=20.00%3BEUR%3B2.00", server.Last.Body);
    }

    [Fact]
    public void Delete_sends_force_cascade_and_accepts_no_content()
    {
        server.Status = 204;

        ProductService.delete(server.Context(), "P1", true);

        Assert.Equal("DELETE", server.Last.Method);
        Assert.Equal("/core/v2/rest/product/P1?forceCascade=true", server.Last.PathAndQuery);
    }

    [Fact]
    public void Validate_indexes_module_parameters_and_parses_result()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("ProductModuleValidation",
            ("productModuleNumber", "M1"), ("valid", "true")));
        var parameters = new ValidationParameters();
        parameters.setProductNumber("P1");
        parameters.put("M1", "sessionId", "s1");
        parameters.put("M2", "nodeSecret", "n2");

        var result = LicenseeService.validate(server.Context(), "L1", parameters);

        Assert.Equal("/core/v2/rest/licensee/L1/validate", server.Last.PathAndQuery);
        Assert.Equal("productNumber=P1&productModuleNumber0=M1&sessionId0=s1&productModuleNumber1=M2&nodeSecret1=n2", server.Last.Body);
        Assert.Equal("true", result.getProductModuleValidation("M1")["valid"].value);
        Assert.Equal(new DateTime(2030, 1, 2, 3, 4, 5, DateTimeKind.Utc), result.getTtl().ToUniversalTime());
    }

    [Fact]
    public void Api_error_becomes_NetLicensingException_with_server_message_and_WebException_cause()
    {
        server.Status = 400;
        server.Response = FakeServer.Xml("", "<ns2:info id=\"NotFoundException\" type=\"error\">Requested licensee does not exist</ns2:info>");

        var error = Assert.Throws<NetLicensingException>(() => LicenseeService.get(server.Context(), "nope"));

        Assert.Contains("Requested licensee does not exist", error.Message);
        Assert.IsType<WebException>(error.InnerException);
    }

    [Fact]
    public void Non_xml_error_body_is_reported_as_NetLicensingException()
    {
        server.Status = 502;
        server.Response = "<html>Bad Gateway";

        var error = Assert.Throws<NetLicensingException>(() => LicenseeService.get(server.Context(), "L1"));

        Assert.Contains("<html>Bad Gateway", error.Message);
    }

    [Fact]
    public void Non_positive_timeout_is_rejected()
    {
        Assert.Throws<NetLicensingException>(
            () => LicenseeService.validate(server.Context(), "L1", new ValidationParameters(), 0));
    }

    [Fact]
    public void Offline_validation_accepts_a_correctly_signed_file()
    {
        var context = new Context { publicKey = Fixture("rsa_public.pem") };

        var result = ValidationService.validateOffline(context, Fixture("Isb-DEMO.xml"));

        Assert.Equal("true", result.getProductModuleValidation("Msb-DEMO")["valid"].value);
    }

    [Fact]
    public void Offline_validation_rejects_a_wrong_key()
    {
        var context = new Context { publicKey = Fixture("rsa_public_wrong.pem") };

        Assert.Throws<NetLicensingException>(() => ValidationService.validateOffline(context, Fixture("Isb-DEMO.xml")));
    }

    [Fact]
    public void Offline_validation_rejects_tampered_content()
    {
        var context = new Context { publicKey = Fixture("rsa_public.pem") };
        var tampered = Fixture("Isb-DEMO.xml").Replace("2021-04-21", "2099-04-21");

        Assert.Throws<NetLicensingException>(() => ValidationService.validateOffline(context, tampered));
    }
}
