using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

/// <summary>Parsing and serialization of the entities, checked through the services that use them.</summary>
public sealed class EntityTests : IDisposable
{
    private readonly FakeServer server = new();

    public void Dispose() => server.Dispose();

    private T Get<T>(string item, Func<Context, T> call)
    {
        server.Response = FakeServer.Xml(item);
        return call(server.Context());
    }

    [Fact]
    public void Product_with_discounts_round_trips()
    {
        var product = Get(
            "<ns2:item type=\"Product\">" +
            "<ns2:property name=\"number\">P1</ns2:property><ns2:property name=\"active\">true</ns2:property>" +
            "<ns2:property name=\"name\">App</ns2:property><ns2:property name=\"version\">2.0</ns2:property>" +
            "<ns2:list name=\"discount\"><ns2:property name=\"totalPrice\">100.00</ns2:property><ns2:property name=\"currency\">EUR</ns2:property><ns2:property name=\"amountPercent\">10</ns2:property></ns2:list>" +
            "<ns2:list name=\"discount\"><ns2:property name=\"totalPrice\">200.00</ns2:property><ns2:property name=\"currency\">EUR</ns2:property><ns2:property name=\"amountFix\">25.50</ns2:property></ns2:list>" +
            "</ns2:item>",
            c => ProductService.get(c, "P1"));

        Assert.Equal("App", product.name);
        Assert.Equal("2.0", product.productProperties["version"]);
        var discounts = product.getProductDiscounts();
        Assert.Equal(2, discounts.Count);
        Assert.Equal(100m, discounts[0].getTotalPrice());
        Assert.Equal("EUR", discounts[0].getCurrency());
        Assert.Equal(10, discounts[0].getAmountPercent());
        Assert.Equal(0m, discounts[0].getAmountFix());
        Assert.Equal(25.5m, discounts[1].amountFix);
        Assert.Equal("100.00;EUR;10%", discounts[0].ToString());
        Assert.Equal("200.00;EUR;25.50", discounts[1].ToString());
        Assert.Equal("Product[number=P1, active=True, version=2.0, discount=100.00;EUR;10%, discount=200.00;EUR;25.50]", product.ToString());

        ProductService.update(server.Context(), "P1", product);
        Assert.Equal("number=P1&active=True&name=App&version=2.0&discount=100.00%3BEUR%3B10%25&discount=200.00%3BEUR%3B25.50", server.Last.Body);
    }

    [Fact]
    public void Clearing_product_discounts_sends_an_empty_discount()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Product", ("number", "P1")));
        var product = new Product();
        product.setProductDiscounts(new List<ProductDiscount>());

        ProductService.update(server.Context(), "P1", product);

        Assert.Equal("number=P1&discount=", server.Last.Body);
        Assert.Equal("Product[number=P1, active=, discount=]", product.ToString());
    }

    [Fact]
    public void Discount_amounts_exclude_each_other()
    {
        var discount = new ProductDiscount { amountFix = 5m };
        discount.amountPercent = 10;
        Assert.Equal(0m, discount.amountFix);
        discount.amountFix = 5m;
        Assert.Equal(0, discount.amountPercent);

        var product = new Product();
        Assert.Same(product, discount.setProduct(product).getProduct());
    }

    [Fact]
    public void ProductModule_round_trips()
    {
        var module = Get(FakeServer.Item("ProductModule",
                ("number", "M1"), ("active", "false"), ("name", "Core"), ("licensingModel", "Subscription"), ("productNumber", "P1"), ("yellowThreshold", "30")),
            c => ProductModuleService.get(c, "M1"));

        Assert.False(module.active);
        Assert.Equal("Core", module.name);
        Assert.Equal("Subscription", module.licensingModel);
        Assert.Equal("P1", module.productNumber);
        Assert.Equal("30", module.productModuleProperties["yellowThreshold"]);
        Assert.Equal("ProductModule[number=M1, active=False, productNumber=P1, name=Core, licensingModel=Subscription, yellowThreshold=30]", module.ToString());
    }

    [Fact]
    public void LicenseTemplate_round_trips()
    {
        var template = Get(FakeServer.Item("LicenseTemplate",
                ("number", "T1"), ("name", "Year"), ("productModuleNumber", "M1"), ("licenseType", "TIMEVOLUME"), ("price", "99.90"),
                ("currency", "EUR"), ("automatic", "true"), ("hidden", "false"), ("hideLicenses", "true"), ("timeVolume", "1"), ("timeVolumePeriod", "YEAR")),
            c => LicenseTemplateService.get(c, "T1"));

        Assert.Equal("Year", template.name);
        Assert.Equal("M1", template.productModuleNumber);
        Assert.Equal("TIMEVOLUME", template.licenseType);
        Assert.Equal(99.9m, template.price);
        Assert.Equal("EUR", template.currency);
        Assert.True(template.automatic);
        Assert.False(template.hidden);
        Assert.True(template.hideLicenses);
        Assert.Equal("YEAR", template.licenseTemplateProperties["timeVolumePeriod"]);
        Assert.Equal("LicenseTemplate[number=T1, active=, name=Year, productModuleNumber=M1, licenseType=TIMEVOLUME, price=99.90, currency=EUR, automatic=True, hidden=False, hideLicenses=True, timeVolume=1, timeVolumePeriod=YEAR]", template.ToString());

        LicenseTemplateService.update(server.Context(), "T1", template);
        Assert.Equal("number=T1&name=Year&productModuleNumber=M1&licenseType=TIMEVOLUME&price=99.90&currency=EUR&automatic=True&hidden=False&hideLicenses=True&timeVolume=1&timeVolumePeriod=YEAR", server.Last.Body);
    }

    [Fact]
    public void Licensee_License_Transaction_Token_and_PaymentMethod_round_trip()
    {
        var licensee = Get(FakeServer.Item("Licensee", ("number", "L1"), ("productNumber", "P1"), ("aliases", "[\"a\"]")), c => LicenseeService.get(c, "L1"));
        Assert.Equal("Licensee[number=L1, active=, productNumber=P1, aliases=[\"a\"]]", licensee.ToString());

        var license = Get(FakeServer.Item("License", ("number", "LC1"), ("licenseeNumber", "L1"), ("licenseTemplateNumber", "T1"), ("startDate", "2026-01-01")), c => LicenseService.get(c, "LC1"));
        Assert.Equal("L1", license.licenseeNumber);
        Assert.Equal("T1", license.licenseTemplateNumber);
        Assert.Equal("License[number=LC1, active=, licenseeNumber=L1, licenseTemplateNumber=T1, startDate=2026-01-01]", license.ToString());

        var transaction = Get(FakeServer.Item("Transaction", ("number", "TR1"), ("status", "CLOSED")), c => TransactionService.get(c, "TR1"));
        Assert.Equal("CLOSED", transaction.transactionProperties["status"]);
        Assert.Equal("Transaction[number=TR1, active=, status=CLOSED]", transaction.ToString());

        var token = Get(FakeServer.Item("Token", ("number", "TK1"), ("tokenType", "SHOP"), ("shopURL", "https://shop")), c => TokenService.get(c, "TK1"));
        Assert.Equal("https://shop", token.tokenProperties["shopURL"]);
        Assert.Equal("Token[number=TK1, active=, tokenType=SHOP, shopURL=https://shop]", token.ToString());

        var method = Get(FakeServer.Item("PaymentMethod", ("number", "PAYPAL"), ("paypal.subject", "me")), c => PaymentMethodService.get(c, "PAYPAL"));
        Assert.Equal("me", method.paymentMethodProperties["paypal.subject"]);
        Assert.Equal("PaymentMethod[number=PAYPAL, active=, paypal.subject=me]", method.ToString());
    }

    [Fact]
    public void Token_type_defaults_to_DEFAULT()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Token", ("number", "TK1")));

        TokenService.create(server.Context(), new Token());
        Assert.Equal("tokenType=DEFAULT", server.Last.Body);

        var shop = new Token { tokenType = Constants.Token.TYPE_SHOP };
        shop.tokenProperties[Constants.Licensee.LICENSEE_NUMBER] = "L1";
        TokenService.create(server.Context(), shop);
        Assert.Equal("tokenType=SHOP&licenseeNumber=L1", server.Last.Body);
    }

    [Fact]
    public void Response_only_fields_are_not_sent_back_on_update()
    {
        var license = Get(FakeServer.Item("License", ("number", "LC1"), ("licenseeNumber", "L1"), ("licenseTemplateNumber", "T1"),
                ("price", "10.00"), ("currency", "EUR"), ("productModuleNumber", "M1"), ("inUse", "false")),
            c => LicenseService.get(c, "LC1"));
        LicenseService.update(server.Context(), "LC1", null, license);
        Assert.Equal("number=LC1&licenseeNumber=L1&licenseTemplateNumber=T1", server.Last.Body);

        var template = Get(FakeServer.Item("LicenseTemplate", ("number", "T1"), ("name", "Year"),
                ("productModuleName", "Module"), ("inUse", "false")),
            c => LicenseTemplateService.get(c, "T1"));
        LicenseTemplateService.update(server.Context(), "T1", template);
        Assert.Equal("number=T1&name=Year", server.Last.Body);

        var transaction = Get(FakeServer.Item("Transaction", ("number", "TR1"), ("status", "CLOSED"),
                ("datecreated", "2026-01-01T00:00:00Z"), ("dateclosed", "2026-01-02T00:00:00Z"), ("paymentMethod", "PAYPAL")),
            c => TransactionService.get(c, "TR1"));
        TransactionService.update(server.Context(), "TR1", transaction);
        Assert.Equal("number=TR1&status=CLOSED&paymentMethod=PAYPAL", server.Last.Body);
    }

    [Fact]
    public void Payment_method_is_sent_when_a_transaction_is_created()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Transaction", ("number", "TR1"), ("status", "PENDING")));
        var transaction = new Transaction();
        transaction.transactionProperties["paymentMethod"] = "PAYPAL";

        TransactionService.create(server.Context(), transaction);

        Assert.Equal("paymentMethod=PAYPAL", server.Last.Body);
    }

    [Fact]
    public void Token_response_only_properties_are_not_sent()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Token", ("number", "TK1")));
        var token = new Token { tokenType = Constants.Token.TYPE_SHOP };
        foreach (var name in new[] { "shopURL", "vendorNumber", "oAuth", "customerPortalURL" })
            token.tokenProperties[name] = "x";

        TokenService.create(server.Context(), token);

        Assert.Equal("tokenType=SHOP", server.Last.Body);
    }

    [Fact]
    public void Unexpected_item_type_is_rejected()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Product", ("number", "P1")));
        var context = server.Context();

        Assert.Contains("expected 'Licensee'", Assert.Throws<NetLicensingException>(() => LicenseeService.get(context, "P1")).Message);
        Assert.Throws<NetLicensingException>(() => LicenseService.get(context, "P1"));
        Assert.Throws<NetLicensingException>(() => LicenseTemplateService.get(context, "P1"));
        Assert.Throws<NetLicensingException>(() => ProductModuleService.get(context, "P1"));
        Assert.Throws<NetLicensingException>(() => TransactionService.get(context, "P1"));
        Assert.Throws<NetLicensingException>(() => TokenService.get(context, "P1"));
        Assert.Throws<NetLicensingException>(() => PaymentMethodService.get(context, "P1"));
        Assert.Throws<NetLicensingException>(() => BundleService.get(context, "P1"));
        Assert.Throws<NetLicensingException>(() => NotificationService.get(context, "P1"));
        Assert.Throws<NetLicensingException>(() => UtilityService.listCountries(context));

        server.Response = FakeServer.Xml(FakeServer.Item("Licensee", ("number", "L1")));
        Assert.Throws<NetLicensingException>(() => ProductService.get(context, "L1"));
    }

    [Fact]
    public void Malformed_values_are_reported()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Licensee", ("number", "L1"), ("active", "maybe")));
        Assert.Contains("boolean", Assert.Throws<NetLicensingException>(() => LicenseeService.get(server.Context(), "L1")).Message);

        server.Response = FakeServer.Xml(FakeServer.Item("LicenseTemplate", ("number", "T1"), ("price", "ten")));
        Assert.Contains("decimal", Assert.Throws<NetLicensingException>(() => LicenseTemplateService.get(server.Context(), "T1")).Message);
    }

    [Fact]
    public void Validation_result_holds_licensee_and_nested_lists()
    {
        server.Response = FakeServer.Xml(
            FakeServer.Item("Licensee", ("licenseeNumber", "L1")) +
            "<ns2:item type=\"ProductModuleValidation\">" +
            "<ns2:property name=\"productModuleNumber\">M1</ns2:property><ns2:property name=\"valid\">true</ns2:property>" +
            "<ns2:list name=\"F1\"><ns2:property name=\"valid\">false</ns2:property>" +
            "<ns2:list name=\"session\"><ns2:property name=\"sessionId\">s1</ns2:property></ns2:list></ns2:list>" +
            "</ns2:item>" +
            FakeServer.Item("VendorDataExport", ("ignored", "x")));

        var result = ValidationService.validate(server.Context(), "L1", new ValidationParameters());

        Assert.Equal("L1", result.getLicenseeNumber());
        Assert.Single(result.getValidations());
        var module = result.getProductModuleValidation("M1");
        Assert.Equal("false", module["F1"]["valid"].value);
        Assert.Equal("s1", module["F1"]["session"]["sessionId"].value);
        Assert.Empty(result.getProductModuleValidation("unknown").properties);
        Assert.Equal("ProductModuleValidation[ProductModule<M1>{valid=true, F1={valid=false, session={sessionId=s1}}}]", result.ToString());
    }

    [Fact]
    public void Validation_result_takes_licensee_number_from_number_property()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Licensee", ("number", "L2")));

        Assert.Equal("L2", ValidationService.validate(server.Context(), "L2", new ValidationParameters()).getLicenseeNumber());
    }

    [Fact]
    public void Validation_item_without_module_number_is_rejected()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("ProductModuleValidation", ("valid", "true")));

        Assert.Throws<NetLicensingException>(() => ValidationService.validate(server.Context(), "L1", new ValidationParameters()));
    }

    [Fact]
    public void Validation_parameters_send_licensee_properties_and_offline_flag()
    {
        server.Response = FakeServer.Xml("");
        var parameters = new ValidationParameters();
        parameters.setLicenseeName("Jane");
        parameters.setForOfflineUse(true);
        parameters.getProductModuleValidationParameters("M1")["nodeSecret"] = "n1";

        Assert.Equal("Jane", parameters.getLicenseeName());
        Assert.True(parameters.isForOfflineUse());

        ValidationService.validate(server.Context(), "L1", parameters);
        Assert.Equal("forOfflineUse=true&licenseeName=Jane&productModuleNumber0=M1&nodeSecret0=n1", server.Last.Body);
    }

#pragma warning disable CS0618 // the obsolete members still have to work
    [Fact]
    public void Obsolete_validate_overload_still_sends_product_and_licensee_name()
    {
        server.Response = FakeServer.Xml("");
        var parameters = new ValidationParameters();
        parameters.setLicenseeSecret("secret");
        Assert.Equal("secret", parameters.getLicenseeSecret());

        LicenseeService.validate(server.Context(), "L1", "P1", "Jane", parameters);

        Assert.Equal("productNumber=P1&licenseeSecret=secret&licenseeName=Jane", server.Last.Body);
    }
#pragma warning restore CS0618

    [Fact]
    public void Shop_url_contains_vendor_and_licensee()
    {
        var context = new Context { baseUrl = "https://go.netlicensing.io/core/v2/rest", vendorNumber = "V1" };

        Assert.Equal("https://go.netlicensing.io/core/v2/rest/app/v2/content/shop.xhtml?vendorNumber=V1&licenseeNumber=L1", context.getShopURL("L1"));
    }

    [Fact]
    public void Offline_validation_rejects_unsigned_and_double_signed_files()
    {
        var key = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "rsa_public.pem"));
        var signed = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Isb-DEMO.xml"));
        var context = new Context { publicKey = key };

        var unsigned = Assert.Throws<NetLicensingException>(() => ValidationService.validateOffline(context, FakeServer.Xml("")));
        Assert.IsAssignableFrom<System.Security.Cryptography.CryptographicException>(unsigned.InnerException);

        var signature = signed.Substring(signed.IndexOf("<Signature>"), signed.IndexOf("</Signature>") + "</Signature>".Length - signed.IndexOf("<Signature>"));
        var doubled = signed.Replace(signature, signature + signature);
        var doubleSigned = Assert.Throws<NetLicensingException>(() => ValidationService.validateOffline(context, doubled));
        Assert.IsAssignableFrom<System.Security.Cryptography.CryptographicException>(doubleSigned.InnerException);
    }
}
