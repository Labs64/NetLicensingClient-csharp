using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

/// <summary>Operations and options of the OpenAPI spec that the original client did not cover.</summary>
public sealed class ApiCoverageTests : IDisposable
{
    private readonly FakeServer server = new();

    public void Dispose() => server.Dispose();

    private static string Paged(string items) => FakeServer.Xml(items)
        .Replace("<ns2:items>", "<ns2:items pagenumber=\"1\" itemsnumber=\"2\" totalpages=\"3\" totalitems=\"5\" hasnext=\"true\">");

    private static void AssertPage<T>(Page<T> page)
    {
        Assert.Equal(2, page.Count);
        Assert.Equal(1, page.pageNumber);
        Assert.Equal(2, page.itemsNumber);
        Assert.Equal(3, page.totalPages);
        Assert.Equal(5, page.totalItems);
        Assert.True(page.hasNext);
    }

    [Fact]
    public async Task List_results_carry_paging_information()
    {
        server.Response = Paged(FakeServer.Item("Licensee", ("number", "L1")) + FakeServer.Item("Licensee", ("number", "L2")));

        AssertPage(Assert.IsType<Page<Licensee>>(LicenseeService.list(server.Context(), "page=1;items=2")));
        AssertPage(await LicenseeService.listAsync(server.Context(), "page=1;items=2"));
        Assert.Equal("/core/v2/rest/licensee?filter=page%3D1%3Bitems%3D2", server.Last.PathAndQuery);
    }

    [Fact]
    public void Page_without_paging_attributes_describes_a_single_page()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Product", ("number", "P1")));

        var page = Assert.IsType<Page<Product>>(ProductService.list(server.Context(), null));

        Assert.Equal(0, page.pageNumber);
        Assert.Equal(1, page.itemsNumber);
        Assert.Equal(1, page.totalPages);
        Assert.Equal(1, page.totalItems);
        Assert.False(page.hasNext);
    }

    [Fact]
    public async Task Dry_run_is_sent_with_validation()
    {
        server.Response = FakeServer.Xml("");
        var parameters = new ValidationParameters();
        parameters.setDryRun(true);

        LicenseeService.validate(server.Context(), "L1", parameters);
        Assert.Equal("dryRun=true", server.Last.Body);
        await LicenseeService.validateAsync(server.Context(), "L1", parameters);
        Assert.Equal("dryRun=true", server.Last.Body);
        Assert.True(parameters.isDryRun());
    }

    [Fact]
    public async Task License_update_sends_transaction_number()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("License", ("number", "LC1")));

        LicenseService.update(server.Context(), "LC1", "TR1", new License { active = false });
        Assert.Equal("active=False&transactionNumber=TR1", server.Last.Body);
        await LicenseService.updateAsync(server.Context(), "LC1", "TR1", new License { active = false });
        Assert.Equal("active=False&transactionNumber=TR1", server.Last.Body);

        LicenseService.update(server.Context(), "LC1", null, new License { active = false });
        Assert.Equal("active=False", server.Last.Body);
    }

    [Fact]
    public async Task License_delete_can_force_cascade()
    {
        server.Status = 204;

        LicenseService.delete(server.Context(), "LC1", true);
        Assert.Equal("/core/v2/rest/license/LC1?forceCascade=true", server.Last.PathAndQuery);
        await LicenseService.deleteAsync(server.Context(), "LC1", true);
        Assert.Equal("/core/v2/rest/license/LC1?forceCascade=true", server.Last.PathAndQuery);
    }

    [Fact]
    public async Task Payment_methods_can_be_filtered()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("PaymentMethod", ("number", "PAYPAL")));

        PaymentMethodService.list(server.Context(), "active=true");
        Assert.Equal("/core/v2/rest/paymentmethod?filter=active%3Dtrue", server.Last.PathAndQuery);
        await PaymentMethodService.listAsync(server.Context(), "active=true");
        Assert.Equal("/core/v2/rest/paymentmethod?filter=active%3Dtrue", server.Last.PathAndQuery);
    }

    [Fact]
    public async Task Promo_code_resolves_to_discount_template()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("LicenseTemplate",
            ("number", "D1"), ("licenseType", "FEATURE"), ("promoCode", "SPRING"), ("discountType", "PERCENT"), ("discountAmount", "10")));

        var template = ProductService.resolveDiscount(server.Context(), "P1", "SPRING", 49.9m);
        Assert.Equal("POST", server.Last.Method);
        Assert.Equal("/core/v2/rest/product/P1/discount/SPRING/resolve", server.Last.PathAndQuery);
        Assert.Equal("cartTotal=49.90", server.Last.Body);
        Assert.Equal("D1", template.number);
        Assert.Equal("10", template.licenseTemplateProperties["discountAmount"]);

        await ProductService.resolveDiscountAsync(server.Context(), "P1", "SPRING");
        Assert.Equal("", server.Last.Body);
    }

    [Fact]
    public async Task Order_confirmation_is_sent_for_a_transaction()
    {
        server.Status = 204;

        TransactionService.sendOrderConfirmation(server.Context(), "TR1");
        Assert.Equal("GET", server.Last.Method);
        Assert.Equal("/core/v2/rest/transaction/TR1/sendorderconfirmation", server.Last.PathAndQuery);
        await TransactionService.sendOrderConfirmationAsync(server.Context(), "TR1");
        Assert.Equal("/core/v2/rest/transaction/TR1/sendorderconfirmation", server.Last.PathAndQuery);
    }

    [Fact]
    public async Task Countries_are_listed()
    {
        server.Response = FakeServer.Xml(
            FakeServer.Item("Country", ("code", "DE"), ("name", "Germany"), ("vatPercent", "19"), ("isEu", "true")) +
            FakeServer.Item("Country", ("code", "US"), ("name", "United States"), ("isEu", "false")));

        var countries = UtilityService.listCountries(server.Context());
        Assert.Equal("/core/v2/rest/utility/countries", server.Last.PathAndQuery);
        Assert.Equal(2, countries.Count);
        Assert.Equal("DE", countries[0].code);
        Assert.Equal("Germany", countries[0].name);
        Assert.Equal(19m, countries[0].vatPercent);
        Assert.True(countries[0].isEu);
        Assert.Null(countries[1].vatPercent);
        Assert.Equal("Country[code=DE, name=Germany, vatPercent=19.00, isEu=True]", countries[0].ToString());

        Assert.Equal(2, (await UtilityService.listCountriesAsync(server.Context())).Count);
    }

    [Fact]
    public async Task Currencies_are_listed()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("Currency", ("name", "EUR")) + FakeServer.Item("Currency", ("name", "USD")));

        Assert.Equal(new[] { "EUR", "USD" }, UtilityService.listCurrencies(server.Context()));
        Assert.Equal("/core/v2/rest/utility/currencies", server.Last.PathAndQuery);
        Assert.Equal(new[] { "EUR", "USD" }, await UtilityService.listCurrenciesAsync(server.Context()));
    }

    [Fact]
    public async Task Pricing_table_is_rendered_as_html()
    {
        server.Response = "<div class=\"nlic-pricing-table\">Basic</div>";

        var html = LicensingModelService.renderPricingTable(server.Context(), "M1");
        Assert.Equal("<div class=\"nlic-pricing-table\">Basic</div>", html);
        Assert.Equal("text/html", server.Last.Accept);
        Assert.Equal("/core/v2/rest/licensingmodel/PricingTable/render?productModuleNumber=M1", server.Last.PathAndQuery);

        Assert.Equal(html, await LicensingModelService.renderPricingTableAsync(server.Context(), "M1"));
        Assert.Equal("text/html", server.Last.Accept);
    }

    [Fact]
    public async Task Pricing_table_error_is_reported_with_its_message()
    {
        server.Status = 400;
        server.Response = FakeServer.Xml("", "<ns2:info id=\"IllegalOperationException\" type=\"error\">Not a pricing table</ns2:info>");

        var error = Assert.Throws<NetLicensingException>(() => LicensingModelService.renderPricingTable(server.Context(), "M1"));
        Assert.Contains("Not a pricing table", error.Message);
        Assert.Equal("IllegalOperationException", error.errorId);
        await Assert.ThrowsAsync<NetLicensingException>(() => LicensingModelService.renderPricingTableAsync(server.Context(), "M1"));
    }

    [Fact]
    public async Task Report_is_returned_with_its_lists()
    {
        server.Response = FakeServer.Xml(
            "<ns2:item type=\"Chart\">" +
            "<ns2:list name=\"Properties\"><ns2:property name=\"unit\">month</ns2:property></ns2:list>" +
            "<ns2:list name=\"RequestsPerDay\"><ns2:property name=\"data\">[[1512086400000,8664]]</ns2:property></ns2:list>" +
            "</ns2:item>");

        var report = ReportingService.getReport(server.Context(), Constants.Reporting.REQUESTS_DAY, "unit=month");
        Assert.Equal("/core/v2/rest/reporting/requests-day?filter=unit%3Dmonth", server.Last.PathAndQuery);
        Assert.Equal("month", report["Properties"]["unit"].value);
        Assert.Equal("[[1512086400000,8664]]", report["RequestsPerDay"]["data"].value);

        report = await ReportingService.getReportAsync(server.Context(), Constants.Reporting.REQUESTS_DAY);
        Assert.Equal("/core/v2/rest/reporting/requests-day", server.Last.PathAndQuery);
        Assert.Equal("month", report["Properties"]["unit"].value);
    }

    [Fact]
    public async Task Errors_carry_status_code_and_error_id()
    {
        server.Status = 400;
        server.Response = FakeServer.Xml("", "<ns2:info id=\"NotFoundException\" type=\"error\">Requested licensee does not exist</ns2:info>");

        var error = Assert.Throws<NetLicensingException>(() => LicenseeService.get(server.Context(), "nope"));
        Assert.Equal(400, error.statusCode);
        Assert.Equal("NotFoundException", error.errorId);

        error = await Assert.ThrowsAsync<NetLicensingException>(() => LicenseeService.getAsync(server.Context(), "nope"));
        Assert.Equal(400, error.statusCode);
        Assert.Equal("NotFoundException", error.errorId);
    }

    [Fact]
    public async Task Rejected_credentials_report_status_401()
    {
        var context = server.Context();
        context.securityMode = SecurityMode.ANONYMOUS_IDENTIFICATION;

        var error = Assert.Throws<NetLicensingException>(() => LicenseeService.get(context, "L1"));
        Assert.Equal(401, error.statusCode);
        Assert.Null(error.errorId);
        Assert.Contains("401", error.Message);

        error = await Assert.ThrowsAsync<NetLicensingException>(() => LicenseeService.getAsync(context, "L1"));
        Assert.Equal(401, error.statusCode);
    }

    [Fact]
    public void Errors_without_a_response_have_no_status_code()
    {
        var context = server.Context();
        context.baseUrl = "http://localhost:1";

        var error = Assert.Throws<NetLicensingException>(() => LicenseeService.get(context, "L1"));
        Assert.Null(error.statusCode);
    }

    [Fact]
    public async Task Validation_file_is_returned_unchanged_for_offline_validation()
    {
        var file = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Isb-DEMO.xml"));
        server.Response = file;
        var parameters = new ValidationParameters();
        parameters.setForOfflineUse(true);

        var retrieved = ValidationService.retrieveValidationFile(server.Context(), "L1", parameters);
        Assert.Equal(file, retrieved);
        Assert.Equal("/core/v2/rest/licensee/L1/validate", server.Last.PathAndQuery);
        Assert.Equal("forOfflineUse=true", server.Last.Body);
        Assert.Equal(file, await ValidationService.retrieveValidationFileAsync(server.Context(), "L1", parameters));

        var offline = new Context { publicKey = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "rsa_public.pem")) };
        Assert.Equal("true", ValidationService.validateOffline(offline, retrieved).getProductModuleValidation("Msb-DEMO")["valid"].value);
    }

    [Fact]
    public void Validation_file_signature_is_checked_when_a_public_key_is_set()
    {
        server.Response = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Isb-DEMO.xml"));
        var context = server.Context();
        context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
        context.apiKey = "key-123";
        context.publicKey = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "rsa_public_wrong.pem"));

        Assert.Throws<NetLicensingException>(() => ValidationService.retrieveValidationFile(context, "L1", new ValidationParameters()));
    }

    [Fact]
    public void Spec_enum_values_are_available_as_constants()
    {
        Assert.Equal("Discount", Constants.LicensingModel.Discount.NAME);
        Assert.Equal("ACTION", Constants.Token.TYPE_ACTION);
        Assert.Equal("ROLE_APIKEY_LICENSEE", Constants.ApiKeyRole.ROLE_APIKEY_LICENSEE);
        Assert.Equal("TIMEVOLUME", Constants.LicenseType.TIMEVOLUME);
        Assert.Equal("MONTH", Constants.TimeVolumePeriod.MONTH);
        Assert.Equal("CLOSED", Constants.TransactionStatus.CLOSED);
        Assert.Equal("OBTAIN_BUNDLE", Constants.TransactionSource.OBTAIN_BUNDLE);
        Assert.Equal("STRIPE", Constants.PaymentMethodType.STRIPE);
        Assert.Equal("USD", Constants.Currency.USD);
    }
}
