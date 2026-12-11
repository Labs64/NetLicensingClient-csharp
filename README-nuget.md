C# client for the [NetLicensing RESTful API](https://netlicensing.io/wiki/restful-api). Use it to check licenses from your application and to manage products, licensees and licenses from your back office.

Runs on .NET Framework 4.6.2+, .NET Standard 2.0 and .NET 8+. Every call exists in a blocking form and as an `...Async` method.

## Validate a license

```csharp
using NetLicensingClient;
using NetLicensingClient.Entities;

var context = new Context
{
    securityMode = SecurityMode.APIKEY_IDENTIFICATION,
    apiKey = "YOUR_API_KEY"
};

var parameters = new ValidationParameters();
parameters.setProductNumber("P001");

ValidationResult result = await LicenseeService.validateAsync(context, "CUSTOMER-42", parameters);

Composition module = result.getProductModuleValidation("M001");
bool valid = module.properties.ContainsKey("valid") && module["valid"].value == "true";
```

Set `context.publicKey`, with an API key that has the matching private key, to check signed validation responses: a missing or invalid signature throws `NetLicensingException`. Without an API key, online responses are not checked.

`ValidationService.retrieveValidationFile` and `ValidationService.validateOffline` let your application keep working without a connection. Offline validation checks the signature only: compare `getTtl()` with the current time, and `getLicenseeNumber()` with the customer you expect.

## What else it covers

Products, product modules, license templates, licensees, licenses, bundles, transactions, tokens (shop and customer portal links), payment methods, notifications (webhooks), countries, currencies, the pricing table and reports: every operation of the [NetLicensing API](https://netlicensing.io/NetLicensing-API/) except the deprecated `GET` form of validate.

Lists return a `Page<T>` with paging information. Failures throw `NetLicensingException` with the HTTP `statusCode` and NetLicensing's `errorId`, for example `NotFoundException`.

## Documentation

- [Usage guide](https://github.com/Labs64/NetLicensingClient-csharp#readme)
- [Release notes](https://github.com/Labs64/NetLicensingClient-csharp/releases)
- [NetLicensing wiki](https://netlicensing.io/wiki/)
- [API reference](https://netlicensing.io/NetLicensing-API/)
