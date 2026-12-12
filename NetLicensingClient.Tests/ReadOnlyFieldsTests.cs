using System.Text.Json;
using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

/// <summary>The list of response-only fields shared by all NetLicensing clients (Fixtures/read-only-fields.json).</summary>
public sealed class ReadOnlyFieldsTests : IDisposable
{
    private readonly FakeServer server = new();

    public void Dispose() => server.Dispose();

    [Theory]
    [InlineData("Product")]
    [InlineData("ProductModule")]
    [InlineData("LicenseTemplate")]
    [InlineData("Licensee")]
    [InlineData("License")]
    [InlineData("Transaction")]
    [InlineData("Token")]
    [InlineData("Bundle")]
    public void Response_only_fields_are_not_sent_back(string type)
    {
        using var fields = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "read-only-fields.json")));
        var testCase = fields.RootElement.GetProperty(type);
        var readOnly = Names(testCase, "readOnly");
        var sent = Names(testCase, "sent");
        var properties = new[] { "required", "readOnly", "sent" }
            .SelectMany(part => testCase.GetProperty(part).EnumerateObject().Select(p => (p.Name, p.Value.GetString()!)))
            .Append(("number", "X1"))
            .Append(("myCustom", "keep"))
            .ToArray();
        server.Response = FakeServer.Xml(FakeServer.Item(type, properties));

        RoundTrip(type, server.Context());

        var keys = server.Last.Body.Split('&').Select(pair => pair.Split('=')[0]).ToHashSet();
        Assert.Empty(keys.Intersect(readOnly));
        Assert.Subset(keys, sent.Append("myCustom").ToHashSet());
    }

    private static string[] Names(JsonElement testCase, string part) =>
        testCase.GetProperty(part).EnumerateObject().Select(p => p.Name).ToArray();

    private static void RoundTrip(string type, Context c)
    {
        switch (type)
        {
            case "Product": ProductService.update(c, "X1", ProductService.get(c, "X1")); break;
            case "ProductModule": ProductModuleService.update(c, "X1", ProductModuleService.get(c, "X1")); break;
            case "LicenseTemplate": LicenseTemplateService.update(c, "X1", LicenseTemplateService.get(c, "X1")); break;
            case "Licensee": LicenseeService.update(c, "X1", LicenseeService.get(c, "X1")); break;
            case "License": LicenseService.update(c, "X1", null, LicenseService.get(c, "X1")); break;
            case "Transaction": TransactionService.update(c, "X1", TransactionService.get(c, "X1")); break;
            case "Token": TokenService.create(c, TokenService.get(c, "X1")); break;
            case "Bundle": BundleService.update(c, "X1", BundleService.get(c, "X1")); break;
        }
    }
}
