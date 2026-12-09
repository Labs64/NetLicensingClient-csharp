using NetLicensingClient.Entities;
using Xunit;

namespace NetLicensingClient.Tests;

public sealed class BundleAndNotificationTests : IDisposable
{
    private readonly FakeServer server = new();

    public void Dispose() => server.Dispose();

    private static readonly string BundleItem = FakeServer.Item("Bundle",
        ("number", "B1"), ("active", "true"), ("name", "Starter"), ("description", "Both"), ("price", "9.90"),
        ("currency", "EUR"), ("licenseTemplateNumbers", "T1,T2"), ("staleLicenseTemplateNumbers", "T3"),
        ("productNumber", "P1"), ("color", "blue"));

    private static readonly string NotificationItem = FakeServer.Item("Notification",
        ("number", "N1"), ("active", "true"), ("name", "Hook"), ("protocol", "WEBHOOK"),
        ("events", "LICENSEE_CREATED,LICENSE_CREATED"), ("endpoint", "https://example.com/hook"),
        ("payload", "body"), ("color", "blue"));

    private static Bundle NewBundle() => new()
    {
        number = "B1",
        name = "Starter",
        price = 9.9m,
        currency = "EUR",
        licenseTemplateNumbers = new List<string> { "T1", "T2" }
    };

    private static Notification NewNotification() => new()
    {
        number = "N1",
        name = "Hook",
        protocol = Constants.Notification.PROTOCOL_WEBHOOK,
        events = new List<string> { Constants.Notification.EVENT_LICENSEE_CREATED, Constants.Notification.EVENT_LICENSE_CREATED },
        endpoint = "https://example.com/hook"
    };

    [Fact]
    public void Bundle_is_parsed_from_response()
    {
        server.Response = FakeServer.Xml(BundleItem);

        var bundle = BundleService.get(server.Context(), "B1");

        Assert.Equal("/core/v2/rest/bundle/B1", server.Last.PathAndQuery);
        Assert.Equal("B1", bundle.number);
        Assert.True(bundle.active);
        Assert.Equal("Starter", bundle.name);
        Assert.Equal("Both", bundle.description);
        Assert.Equal(9.90m, bundle.price);
        Assert.Equal("EUR", bundle.currency);
        Assert.Equal(new[] { "T1", "T2" }, bundle.licenseTemplateNumbers);
        Assert.Equal(new[] { "T3" }, bundle.staleLicenseTemplateNumbers);
        Assert.Equal("P1", bundle.productNumber);
        Assert.Equal(new Dictionary<string, string> { ["color"] = "blue" }, bundle.bundleProperties);
    }

    [Fact]
    public void Bundle_create_posts_template_numbers_comma_separated()
    {
        server.Response = FakeServer.Xml(BundleItem);

        BundleService.create(server.Context(), NewBundle());

        Assert.Equal("POST", server.Last.Method);
        Assert.Equal("/core/v2/rest/bundle", server.Last.PathAndQuery);
        Assert.Equal("number=B1&name=Starter&price=9.90&currency=EUR&licenseTemplateNumbers=T1%2CT2", server.Last.Body);
    }

    [Fact]
    public void Bundle_update_does_not_send_back_read_only_properties()
    {
        server.Response = FakeServer.Xml(BundleItem);
        var bundle = BundleService.get(server.Context(), "B1");

        BundleService.update(server.Context(), "B1", bundle);

        Assert.Equal("/core/v2/rest/bundle/B1", server.Last.PathAndQuery);
        Assert.DoesNotContain("staleLicenseTemplateNumbers", server.Last.Body);
        Assert.DoesNotContain("productNumber", server.Last.Body);
        Assert.Contains("color=blue", server.Last.Body);
    }

    [Fact]
    public void Bundle_list_and_delete()
    {
        server.Response = FakeServer.Xml(BundleItem);
        Assert.Equal("B1", Assert.Single(BundleService.list(server.Context(), "active=true")).number);
        Assert.Equal("/core/v2/rest/bundle?filter=active%3Dtrue", server.Last.PathAndQuery);

        server.Status = 204;
        BundleService.delete(server.Context(), "B1");
        Assert.Equal("DELETE", server.Last.Method);
        Assert.Equal("/core/v2/rest/bundle/B1", server.Last.PathAndQuery);
    }

    [Fact]
    public void Bundle_obtain_returns_the_created_licenses()
    {
        server.Response = FakeServer.Xml(FakeServer.Item("License", ("number", "LC1")) +
                                         FakeServer.Item("License", ("number", "LC2")));

        var licenses = BundleService.obtain(server.Context(), "B1", "L1");

        Assert.Equal("POST", server.Last.Method);
        Assert.Equal("/core/v2/rest/bundle/B1/obtain", server.Last.PathAndQuery);
        Assert.Equal("licenseeNumber=L1", server.Last.Body);
        Assert.Equal(new[] { "LC1", "LC2" }, licenses.Select(l => l.number));

        BundleService.obtain(server.Context(), "B1", "L1", "TR1");
        Assert.Equal("licenseeNumber=L1&transactionNumber=TR1", server.Last.Body);
    }

    [Fact]
    public void Notification_is_parsed_from_response()
    {
        server.Response = FakeServer.Xml(NotificationItem);

        var notification = NotificationService.get(server.Context(), "N1");

        Assert.Equal("/core/v2/rest/notification/N1", server.Last.PathAndQuery);
        Assert.Equal("N1", notification.number);
        Assert.Equal("Hook", notification.name);
        Assert.Equal("WEBHOOK", notification.protocol);
        Assert.Equal(new[] { "LICENSEE_CREATED", "LICENSE_CREATED" }, notification.events);
        Assert.Equal("https://example.com/hook", notification.endpoint);
        Assert.Equal("body", notification.payload);
        Assert.Equal(new Dictionary<string, string> { ["color"] = "blue" }, notification.notificationProperties);
    }

    [Fact]
    public void Notification_create_list_update_and_delete()
    {
        server.Response = FakeServer.Xml(NotificationItem);

        NotificationService.create(server.Context(), NewNotification());
        Assert.Equal("/core/v2/rest/notification", server.Last.PathAndQuery);
        Assert.Equal("number=N1&name=Hook&protocol=WEBHOOK&events=LICENSEE_CREATED%2CLICENSE_CREATED&endpoint=https%3A%2F%2Fexample.com%2Fhook", server.Last.Body);

        Assert.Single(NotificationService.list(server.Context(), null));
        Assert.Equal("/core/v2/rest/notification", server.Last.PathAndQuery);

        NotificationService.update(server.Context(), "N1", new Notification { name = "Renamed" });
        Assert.Equal("/core/v2/rest/notification/N1", server.Last.PathAndQuery);
        Assert.Equal("number=N1&name=Renamed", server.Last.Body);

        server.Status = 204;
        NotificationService.delete(server.Context(), "N1");
        Assert.Equal("DELETE", server.Last.Method);
    }

    private async Task Same(Func<Context, object> sync, Func<Context, Task<object>> async)
    {
        var expected = sync(server.Context()).ToString();
        var expectedRequest = server.Last;
        var actual = (await async(server.Context())).ToString();

        Assert.Equal(expected, actual);
        Assert.Equal(expectedRequest, server.Last);
    }

    private static string Join(IEnumerable<object> items) => string.Join("|", items);

    [Fact]
    public async Task Bundle_async_methods_match_sync()
    {
        server.Response = FakeServer.Xml(BundleItem);
        await Same(c => BundleService.create(c, NewBundle()), async c => await BundleService.createAsync(c, NewBundle()));
        await Same(c => BundleService.get(c, "B1"), async c => await BundleService.getAsync(c, "B1"));
        await Same(c => Join(BundleService.list(c, null)), async c => Join(await BundleService.listAsync(c)));
        await Same(c => BundleService.update(c, "B1", NewBundle()), async c => await BundleService.updateAsync(c, "B1", NewBundle()));

        server.Response = FakeServer.Xml(FakeServer.Item("License", ("number", "LC1")));
        await Same(c => Join(BundleService.obtain(c, "B1", "L1", "TR1")), async c => Join(await BundleService.obtainAsync(c, "B1", "L1", "TR1")));

        server.Status = 204;
        await Same(c => { BundleService.delete(c, "B1"); return ""; }, async c => { await BundleService.deleteAsync(c, "B1"); return ""; });
    }

    [Fact]
    public async Task Notification_async_methods_match_sync()
    {
        server.Response = FakeServer.Xml(NotificationItem);
        await Same(c => NotificationService.create(c, NewNotification()), async c => await NotificationService.createAsync(c, NewNotification()));
        await Same(c => NotificationService.get(c, "N1"), async c => await NotificationService.getAsync(c, "N1"));
        await Same(c => Join(NotificationService.list(c, null)), async c => Join(await NotificationService.listAsync(c)));
        await Same(c => NotificationService.update(c, "N1", NewNotification()), async c => await NotificationService.updateAsync(c, "N1", NewNotification()));

        server.Status = 204;
        await Same(c => { NotificationService.delete(c, "N1"); return ""; }, async c => { await NotificationService.deleteAsync(c, "N1"); return ""; });
    }
}
