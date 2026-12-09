<a href="https://netlicensing.io"><img src="https://netlicensing.io/img/netlicensing-stage-twitter.jpg" alt="Innovative License Management Solution"></a>

# [Labs64 NetLicensing](https://netlicensing.io) Client (C#)

[![NetLicensing C# Client - CI](https://github.com/Labs64/NetLicensingClient-csharp/workflows/NetLicensing%20C%23%20Client%20-%20CI/badge.svg)](https://github.com/Labs64/NetLicensingClient-csharp/actions?query=workflow%3A%22NetLicensing+C%23+Client+-+CI%22)
[![Nuget](https://img.shields.io/nuget/v/NetLicensingClient-csharp)](https://www.nuget.org/packages/NetLicensingClient-csharp/)
[![Nuget Downloads](https://img.shields.io/nuget/dt/NetLicensingClient-csharp)](https://www.nuget.org/stats/packages/NetLicensingClient-csharp?groupby=Version)
[![Apache License 2.0](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://github.com/Labs64/NetLicensingClient-csharp/blob/master/LICENSE)
[![📖 Documentation](https://img.shields.io/badge/📖%20Documentation-Wiki-AB6543.svg)](https://netlicensing.io/wiki/restful-api)

C# client for the [NetLicensing RESTful API](https://netlicensing.io/wiki/restful-api). Use it to check licenses from
your application and to manage products, licensees and licenses from your back office.

It runs on .NET Framework 4.6.2 and later, .NET Standard 2.0 and .NET 8 or later. Every call exists in a blocking form
and as an `...Async` method.

## Installation

```sh
dotnet add package NetLicensingClient-csharp
```

## Validate a license

This is the call most applications need. It asks NetLicensing whether a customer (a *licensee*) may use your product.

```csharp
using NetLicensingClient;
using NetLicensingClient.Entities;

var context = new Context
{
    securityMode = SecurityMode.APIKEY_IDENTIFICATION,
    apiKey = "YOUR_API_KEY"
};

var parameters = new ValidationParameters();
parameters.setProductNumber("P001");          // needed when the licensee may not exist yet (auto-create)

ValidationResult result = LicenseeService.validate(context, "CUSTOMER-42", parameters);

Composition module = result.getProductModuleValidation("M001");
bool valid = module.properties.ContainsKey("valid") && module["valid"].value == "true";
```

`getProductModuleValidation` returns an empty result for a module that is not in the response, so check that `valid`
is present before reading it. The other properties depend on the licensing model; see
[licensing models](https://netlicensing.io/wiki/licensing-models).

### Module parameters

Some licensing models need extra parameters. Pass them per product module:

```csharp
// Floating: take a session from the pool, return it with "checkIn"
parameters.put("M-FLOATING", "sessionId", sessionId);
parameters.put("M-FLOATING", "action", "checkOut");

// Node-Locked: identify the machine
parameters.put("M-NODE", "nodeSecret", machineFingerprint);

// Pay-per-Use: record three uses
parameters.put("M-PPU", "usedQuantity", "3");
```

See [Floating](https://netlicensing.io/wiki/floating), [Node-Locked](https://netlicensing.io/wiki/node-locked) and
[Pay-per-Use](https://netlicensing.io/wiki/pay-per-use) for the details.

`parameters.setDryRun(true)` runs the validation without saving any changes.

### Signed responses and offline validation

An API key can carry the private key of an RSA key pair. NetLicensing then signs the validation responses made with
that key, and the client checks the signature when the context has the public key:

```csharp
context.publicKey = File.ReadAllText("rsa_public.pem");
ValidationResult result = LicenseeService.validate(context, "CUSTOMER-42", parameters); // throws if the signature does not match
```

To keep working without a connection, fetch a signed validation file while online and check it later:

```csharp
parameters.setForOfflineUse(true);
string file = ValidationService.retrieveValidationFile(context, "CUSTOMER-42", parameters);
File.WriteAllText("license.xml", file);

// later, offline
var offline = new Context { publicKey = File.ReadAllText("rsa_public.pem") };
ValidationResult result = ValidationService.validateOffline(offline, File.ReadAllText("license.xml"));
```

`ValidationResult.getTtl()` returns the time until which the result is valid. See
[offline validation](https://netlicensing.io/wiki/offline-validation).

## Authentication

Every call takes a `Context` with the credentials and the API address.

| `securityMode` | Set | Use it for |
|---|---|---|
| `APIKEY_IDENTIFICATION` | `apiKey` | Code you ship to customers, and integrations that need limited access. |
| `BASIC_AUTHENTICATION` | `username`, `password` | Your own servers and tools. This is full access to the vendor account. |
| `ANONYMOUS_IDENTIFICATION` | nothing | Sends no credentials. |

Each API key has a role that limits what it can do:

| Role | Allows |
|---|---|
| `ROLE_APIKEY_LICENSEE` (default) | validate and transfer licensees, create shop tokens. Use it for keys in client software. |
| `ROLE_APIKEY_ANALYTICS` | the above, plus reading all entities |
| `ROLE_APIKEY_OPERATION` | the above, plus changing licensees and licenses |
| `ROLE_APIKEY_MAINTENANCE` | the above, plus changing products, product modules and license templates |
| `ROLE_APIKEY_ADMIN` | almost everything the account password allows |

`baseUrl` defaults to `https://go.netlicensing.io/core/v2/rest`. See [security](https://netlicensing.io/wiki/security).

You can try everything with the public demo account: user `demo`, password `demo`.

## Managing your account

Each service is a static class with methods named after the API operations.

| Service | Methods |
|---|---|
| `ProductService` | `create`, `get`, `list`, `update`, `delete`, `resolveDiscount` |
| `ProductModuleService` | `create`, `get`, `list`, `update`, `delete` |
| `LicenseTemplateService` | `create`, `get`, `list`, `update`, `delete` |
| `LicenseeService` | `create`, `get`, `list`, `update`, `delete`, `validate`, `transfer` |
| `LicenseService` | `create`, `get`, `list`, `update`, `delete` |
| `ValidationService` | `validate`, `retrieveValidationFile`, `validateOffline` |
| `BundleService` | `create`, `get`, `list`, `update`, `delete`, `obtain` |
| `TransactionService` | `create`, `get`, `list`, `update`, `sendOrderConfirmation` |
| `TokenService` | `create`, `get`, `list`, `delete` |
| `PaymentMethodService` | `get`, `list`, `update` |
| `NotificationService` | `create`, `get`, `list`, `update`, `delete` |
| `UtilityService` | `listLicenseTypes`, `listLicensingModels`, `listCountries`, `listCurrencies` |
| `LicensingModelService` | `renderPricingTable` |
| `ReportingService` | `getReport` |

The [API reference](https://netlicensing.io/NetLicensing-API/) describes every operation and its fields.

```csharp
var licensee = new Licensee { number = "CUSTOMER-42" };
licensee.licenseeProperties["name"] = "Example Ltd";
LicenseeService.create(context, "P001", licensee);

LicenseService.create(context, "CUSTOMER-42", "E-YEARLY", null, new License());

LicenseeService.delete(context, "CUSTOMER-42", forceCascade: true); // also deletes its licenses
```

Entities have typed properties for the common fields and a dictionary for everything else, such as
`licenseeProperties` or `licenseTemplateProperties`. Use the dictionary for fields without a typed property and for
your own custom properties. Values that the API defines as a fixed set, such as license types or token types, are in
`Constants`, for example `Constants.LicenseType.TIMEVOLUME` or `Constants.Token.TYPE_SHOP`.

### Lists, filters and pages

`list` takes a filter of `;`-separated `key=value` pairs, for example `active=true`. A call returns at most 100 items.
The filter also selects the page (`page`, starting at 0) and its size (`items`, up to 100), and can sort with
`sortorder=<property>` and `sortdirection=DESC`.

Lists are returned as `Page<T>`, a `List<T>` with `pageNumber`, `itemsNumber`, `totalPages`, `totalItems` and `hasNext`.
To read everything, request pages until `hasNext` is false:

```csharp
var licensees = new List<Licensee>();
for (int i = 0; ; i++)
{
    Page<Licensee> page = await LicenseeService.listAsync(context, $"page={i};items=100");
    licensees.AddRange(page);
    if (!page.hasNext) break;
}
```

The `...Async` methods return `Page<T>`. The blocking methods are typed `List<T>` for compatibility; cast the result,
for example `(Page<Licensee>)LicenseeService.list(context, filter)`, to read the paging information.

### Selling through NetLicensing Shop

Create a shop token for a licensee and send the customer to its `shopURL`:

```csharp
var token = new Token { tokenType = Constants.Token.TYPE_SHOP };
token.tokenProperties[Constants.Licensee.LICENSEE_NUMBER] = "CUSTOMER-42";
token.tokenProperties[Constants.Token.TOKEN_PROP_SUCCESS_URL] = "https://example.com/thanks";
string url = TokenService.create(context, token).tokenProperties[Constants.Token.TOKEN_PROP_SHOP_URL];
```

An `ACTION` token with `action` set to `Constants.Token.ACTION_LICENSEE_LOGIN` returns a `customerPortalURL` instead,
which opens the [customer portal](https://netlicensing.io/wiki/customer-portal). See
[NetLicensing Shop](https://netlicensing.io/wiki/netlicensing-shop).

### Bundles, notifications, reports

```csharp
// Give a licensee every license of a bundle
List<License> licenses = BundleService.obtain(context, "B001", "CUSTOMER-42");

// Call a webhook whenever a license is created
NotificationService.create(context, new Notification
{
    name = "License created",
    active = true,
    protocol = Constants.Notification.PROTOCOL_WEBHOOK,
    events = new List<string> { Constants.Notification.EVENT_LICENSE_CREATED },
    endpoint = "https://example.com/hook"
});

// API requests and validations over time; each data series is a JSON array of [timestamp, value]
Composition report = ReportingService.getReport(context, Constants.Reporting.REQUESTS_DAY);
string points = report["RequestsPerDay"]["data"].value;
```

See [notifications](https://netlicensing.io/wiki/notifications) and [reporting](https://netlicensing.io/wiki/reporting).

## Async

Every method that calls the API has an `...Async` version that takes an optional `CancellationToken`:

```csharp
ValidationResult result = await LicenseeService.validateAsync(context, "CUSTOMER-42", parameters, cancellationToken);
Page<Product> products = await ProductService.listAsync(context, "active=true", cancellationToken);
```

The async methods share one `HttpClient`, so they reuse connections and are safe to call in parallel, also with
different contexts. Requests time out after 100 seconds; `validate` and `validateAsync` accept a shorter timeout in
milliseconds. Cancelling the token throws `OperationCanceledException`.

## Errors

Every failure throws `NetLicensingException`. It tells you what went wrong:

| Property | Meaning |
|---|---|
| `Message` | The messages NetLicensing returned, or the response body if it was not a NetLicensing response. |
| `statusCode` | HTTP status, or `null` if no response arrived (network error, timeout). |
| `errorId` | NetLicensing's error id, for example `NotFoundException`, or `null`. |
| `InnerException` | The underlying error: `WebException` for blocking calls, `HttpRequestException` or `TimeoutException` for async calls. |

NetLicensing answers a request for something that does not exist with status 400, not 404, so check `errorId`:

```csharp
try
{
    licensee = LicenseeService.get(context, "CUSTOMER-42");
}
catch (NetLicensingException e) when (e.errorId == "NotFoundException")
{
    licensee = null;
}
```

Status 401 means the credentials were rejected, 403 that the API key's role does not allow the call.

## Development

```sh
dotnet build
dotnet test NetLicensingClient.Tests                                 # offline, against a local fake server
dotnet test NetLicensingClient.Tests --collect:"XPlat Code Coverage" # with coverage
dotnet run --project NetLicensingClient-demo                         # full round trip against the demo account
```

The public API must stay compatible with the previous release: `dotnet pack` fails if a change breaks it.

Releases are published to NuGet from `master` when CI passes and the version in
`NetLicensingClient/NetLicensingClient.csproj` is new. What changed in each version is in the
[GitHub releases](https://github.com/Labs64/NetLicensingClient-csharp/releases).

## Support

Report bugs and ask questions in [GitHub Issues](https://github.com/Labs64/NetLicensingClient-csharp/issues).
Pull requests are welcome.

- [NetLicensing](https://netlicensing.io)
- [Wiki](https://netlicensing.io/wiki/)
- [API reference](https://netlicensing.io/NetLicensing-API/)
