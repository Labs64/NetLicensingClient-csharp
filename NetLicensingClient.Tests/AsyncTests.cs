using System.Net.Http;
using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

public sealed class AsyncTests : IDisposable
{
    private readonly FakeServer server = new();

    public void Dispose() => server.Dispose();

    private static string Describe(object? result) => result switch
    {
        null => "",
        System.Collections.IEnumerable list and not string => string.Join("|", list.Cast<object>().Select(Describe)),
        _ => result.ToString()!
    };

    /// <summary>Runs both variants and requires identical requests on the wire and identical results.</summary>
    private async Task Same(string responseItem, Func<Context, object?> sync, Func<Context, Task<object?>> asyncCall)
    {
        server.Response = FakeServer.Xml(responseItem);

        var expected = Describe(sync(server.Context()));
        var expectedRequest = server.Last;
        var actual = Describe(await asyncCall(server.Context()));
        var actualRequest = server.Last;

        Assert.Equal(expected, actual);
        Assert.Equal(expectedRequest, actualRequest);
    }

    private static async Task<object?> Box<T>(Task<T> task) => await task;

    private static async Task<object?> Box(Task task)
    {
        await task;
        return null;
    }

    private static object? Do(Action action)
    {
        action();
        return null;
    }

    [Fact]
    public async Task Product_operations_match()
    {
        var item = FakeServer.Item("Product", ("number", "P1"), ("name", "One"));
        Product New() => new() { number = "P1", name = "One" };

        await Same(item, c => ProductService.create(c, New()), c => Box(ProductService.createAsync(c, New())));
        await Same(item, c => ProductService.get(c, "P1"), c => Box(ProductService.getAsync(c, "P1")));
        await Same(item, c => ProductService.list(c, "active=true"), c => Box(ProductService.listAsync(c, "active=true")));
        await Same(item, c => ProductService.update(c, "P1", New()), c => Box(ProductService.updateAsync(c, "P1", New())));
        await Same("", c => Do(() => ProductService.delete(c, "P1", true)), c => Box(ProductService.deleteAsync(c, "P1", true)));
    }

    [Fact]
    public async Task ProductModule_operations_match()
    {
        var item = FakeServer.Item("ProductModule", ("number", "M1"), ("name", "Module"));
        ProductModule New() => new() { number = "M1", name = "Module", licensingModel = "TryAndBuy" };

        await Same(item, c => ProductModuleService.create(c, "P1", New()), c => Box(ProductModuleService.createAsync(c, "P1", New())));
        await Same(item, c => ProductModuleService.get(c, "M1"), c => Box(ProductModuleService.getAsync(c, "M1")));
        await Same(item, c => ProductModuleService.list(c, null), c => Box(ProductModuleService.listAsync(c)));
        await Same(item, c => ProductModuleService.update(c, "M1", New()), c => Box(ProductModuleService.updateAsync(c, "M1", New())));
        await Same("", c => Do(() => ProductModuleService.delete(c, "M1", false)), c => Box(ProductModuleService.deleteAsync(c, "M1", false)));
    }

    [Fact]
    public async Task LicenseTemplate_operations_match()
    {
        var item = FakeServer.Item("LicenseTemplate", ("number", "T1"), ("price", "12.50"));
        LicenseTemplate New() => new() { number = "T1", name = "Template", licenseType = "FEATURE", price = 12.5m, currency = "EUR" };

        await Same(item, c => LicenseTemplateService.create(c, "M1", New()), c => Box(LicenseTemplateService.createAsync(c, "M1", New())));
        await Same(item, c => LicenseTemplateService.get(c, "T1"), c => Box(LicenseTemplateService.getAsync(c, "T1")));
        await Same(item, c => LicenseTemplateService.list(c, null), c => Box(LicenseTemplateService.listAsync(c)));
        await Same(item, c => LicenseTemplateService.update(c, "T1", New()), c => Box(LicenseTemplateService.updateAsync(c, "T1", New())));
        await Same("", c => Do(() => LicenseTemplateService.delete(c, "T1", true)), c => Box(LicenseTemplateService.deleteAsync(c, "T1", true)));
    }

    [Fact]
    public async Task Licensee_operations_match()
    {
        var item = FakeServer.Item("Licensee", ("number", "L1"), ("productNumber", "P1"));
        Licensee New() => new() { number = "L1" };

        await Same(item, c => LicenseeService.create(c, "P1", New()), c => Box(LicenseeService.createAsync(c, "P1", New())));
        await Same(item, c => LicenseeService.get(c, "L1"), c => Box(LicenseeService.getAsync(c, "L1")));
        await Same(item, c => LicenseeService.list(c, null), c => Box(LicenseeService.listAsync(c)));
        await Same(item, c => LicenseeService.update(c, "L1", New()), c => Box(LicenseeService.updateAsync(c, "L1", New())));
        await Same("", c => Do(() => LicenseeService.delete(c, "L1", true)), c => Box(LicenseeService.deleteAsync(c, "L1", true)));
        await Same("", c => Do(() => LicenseeService.transfer(c, "L1", "L2")), c => Box(LicenseeService.transferAsync(c, "L1", "L2")));
    }

    [Fact]
    public async Task Validate_operations_match()
    {
        var item = FakeServer.Item("ProductModuleValidation", ("productModuleNumber", "M1"), ("valid", "true"));
        ValidationParameters Parameters()
        {
            var parameters = new ValidationParameters();
            parameters.setProductNumber("P1");
            parameters.put("M1", "sessionId", "s1");
            return parameters;
        }

        await Same(item, c => LicenseeService.validate(c, "L1", Parameters()), c => Box(LicenseeService.validateAsync(c, "L1", Parameters())));
        await Same(item, c => ValidationService.validate(c, "L1", Parameters()), c => Box(ValidationService.validateAsync(c, "L1", Parameters())));
    }

    [Fact]
    public async Task License_operations_match()
    {
        var item = FakeServer.Item("License", ("number", "LC1"), ("licenseeNumber", "L1"));
        License New() => new() { number = "LC1" };

        await Same(item, c => LicenseService.create(c, "L1", "T1", "TR1", New()), c => Box(LicenseService.createAsync(c, "L1", "T1", "TR1", New())));
        await Same(item, c => LicenseService.get(c, "LC1"), c => Box(LicenseService.getAsync(c, "LC1")));
        await Same(item, c => LicenseService.list(c, null), c => Box(LicenseService.listAsync(c)));
        await Same(item, c => LicenseService.update(c, "LC1", "TR1", New()), c => Box(LicenseService.updateAsync(c, "LC1", "TR1", New())));
        await Same("", c => Do(() => LicenseService.delete(c, "LC1")), c => Box(LicenseService.deleteAsync(c, "LC1")));
    }

    [Fact]
    public async Task Transaction_token_and_payment_method_operations_match()
    {
        var transaction = FakeServer.Item("Transaction", ("number", "TR1"));
        await Same(transaction, c => TransactionService.create(c, new Transaction()), c => Box(TransactionService.createAsync(c, new Transaction())));
        await Same(transaction, c => TransactionService.get(c, "TR1"), c => Box(TransactionService.getAsync(c, "TR1")));
        await Same(transaction, c => TransactionService.list(c, null), c => Box(TransactionService.listAsync(c)));
        await Same(transaction, c => TransactionService.update(c, "TR1", new Transaction()), c => Box(TransactionService.updateAsync(c, "TR1", new Transaction())));

        var token = FakeServer.Item("Token", ("number", "TK1"));
        await Same(token, c => TokenService.create(c, new Token()), c => Box(TokenService.createAsync(c, new Token())));
        await Same(token, c => TokenService.get(c, "TK1"), c => Box(TokenService.getAsync(c, "TK1")));
        await Same(token, c => TokenService.list(c, null), c => Box(TokenService.listAsync(c)));
        await Same("", c => Do(() => TokenService.delete(c, "TK1")), c => Box(TokenService.deleteAsync(c, "TK1")));

        var method = FakeServer.Item("PaymentMethod", ("number", "PAYPAL"));
        await Same(method, c => PaymentMethodService.get(c, "PAYPAL"), c => Box(PaymentMethodService.getAsync(c, "PAYPAL")));
        await Same(method, c => PaymentMethodService.list(c), c => Box(PaymentMethodService.listAsync(c)));
        await Same(method, c => PaymentMethodService.update(c, "PAYPAL", new PaymentMethod()), c => Box(PaymentMethodService.updateAsync(c, "PAYPAL", new PaymentMethod())));
    }

    [Fact]
    public async Task Utility_operations_match()
    {
        await Same(FakeServer.Item("LicenseType", ("name", "FEATURE")),
            c => UtilityService.listLicenseTypes(c), c => Box(UtilityService.listLicenseTypesAsync(c)));
        await Same(FakeServer.Item("LicensingModelProperties", ("name", "Rental")),
            c => UtilityService.listLicensingModels(c), c => Box(UtilityService.listLicensingModelsAsync(c)));
    }

    [Theory]
    [InlineData(SecurityMode.APIKEY_IDENTIFICATION)]
    [InlineData(SecurityMode.ANONYMOUS_IDENTIFICATION)]
    public async Task Security_modes_match(SecurityMode mode)
    {
        server.RequireAuth = mode != SecurityMode.ANONYMOUS_IDENTIFICATION;
        Context With(Context c)
        {
            c.securityMode = mode;
            c.apiKey = "key-123";
            return c;
        }

        await Same("", c => ProductService.list(With(c), null), c => Box(ProductService.listAsync(With(c))));
    }

    [Fact]
    public async Task No_content_response_to_validate_returns_null()
    {
        server.Status = 204;

        Assert.Null(await LicenseeService.validateAsync(server.Context(), "L1", new ValidationParameters()));
    }

    [Fact]
    public async Task Api_error_becomes_NetLicensingException_with_server_message()
    {
        server.Status = 400;
        server.Response = FakeServer.Xml("", "<ns2:info id=\"x\" type=\"error\">Requested licensee does not exist</ns2:info>");

        var error = await Assert.ThrowsAsync<NetLicensingException>(() => LicenseeService.getAsync(server.Context(), "nope"));

        Assert.Contains("Requested licensee does not exist", error.Message);
        Assert.IsType<HttpRequestException>(error.InnerException);
    }

    [Fact]
    public async Task Non_xml_error_body_is_reported_as_NetLicensingException()
    {
        server.Status = 502;
        server.Response = "<html>Bad Gateway";

        var error = await Assert.ThrowsAsync<NetLicensingException>(() => LicenseeService.getAsync(server.Context(), "L1"));

        Assert.Contains("<html>Bad Gateway", error.Message);
    }

    [Fact]
    public async Task Unreachable_server_is_reported_as_NetLicensingException()
    {
        var context = server.Context();
        context.baseUrl = "http://localhost:1";

        await Assert.ThrowsAsync<NetLicensingException>(() => LicenseeService.getAsync(context, "L1"));
    }

    [Fact]
    public async Task Timeout_is_reported_as_NetLicensingException()
    {
        server.Delay = TimeSpan.FromSeconds(2);

        var error = await Assert.ThrowsAsync<NetLicensingException>(
            () => LicenseeService.validateAsync(server.Context(), "L1", new ValidationParameters(), 100));

        Assert.IsType<TimeoutException>(error.InnerException);
    }

    [Fact]
    public async Task Non_positive_timeout_is_rejected()
    {
        await Assert.ThrowsAsync<NetLicensingException>(
            () => LicenseeService.validateAsync(server.Context(), "L1", new ValidationParameters(), 0));
    }

    [Fact]
    public async Task Caller_cancellation_surfaces_as_OperationCanceledException()
    {
        server.Delay = TimeSpan.FromSeconds(2);
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => LicenseeService.getAsync(server.Context(), "L1", cancellation.Token));
    }

    [Fact]
    public async Task Response_signature_is_verified_when_public_key_and_api_key_are_set()
    {
        server.Response = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Isb-DEMO.xml"));
        var context = server.Context();
        context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
        context.apiKey = "key-123";

        context.publicKey = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "rsa_public.pem"));
        Assert.NotNull(await LicenseeService.validateAsync(context, "L1", new ValidationParameters()));

        context.publicKey = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "rsa_public_wrong.pem"));
        await Assert.ThrowsAsync<NetLicensingException>(
            () => LicenseeService.validateAsync(context, "L1", new ValidationParameters()));
    }
}
