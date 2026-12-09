C# wrapper for Labs64 NetLicensing [RESTful API](https://netlicensing.io/wiki/restful-api)

## How to Use

This minimal example shows how to trigger validation request using APIKey identification.

```csharp
ValidationParameters validationParameters = new ValidationParameters();
validationParameters.setProductNumber("yourProductNumber");
validationParameters.put("yourProductModuleNumber", "paramKey", "paramValue");

Context context = new Context();
context.securityMode = SecurityMode.APIKEY_IDENTIFICATION;
context.apiKey = "apiKeyNumber";
ValidationResult validationResult = LicenseeService.validate(context, "yourLicenseeNumber", validationParameters);
```

## Async

Every service method has an `...Async` counterpart that takes an optional `CancellationToken`:

```csharp
var context = new Context
{
    securityMode = SecurityMode.APIKEY_IDENTIFICATION,
    apiKey = "yourApiKey"
};

var parameters = new ValidationParameters();
parameters.setProductNumber("yourProductNumber");

ValidationResult result = await LicenseeService.validateAsync(context, "yourLicenseeNumber", parameters, cancellationToken);
List<Product> products = await ProductService.listAsync(context, cancellationToken: cancellationToken);
```

Errors are reported as `NetLicensingException`, as in the synchronous methods. The `InnerException` of the async methods is an `HttpRequestException` or a `TimeoutException` (the synchronous methods use `WebException`). Cancelling the token throws `OperationCanceledException`.

## Bundles and notifications

```csharp
// Create licenses for a licensee from all license templates of a bundle
List<License> licenses = BundleService.obtain(context, "yourBundleNumber", "yourLicenseeNumber");

// Call a webhook whenever a license is created
Notification notification = NotificationService.create(context, new Notification
{
    name = "License created",
    active = true,
    protocol = Constants.Notification.PROTOCOL_WEBHOOK,
    events = new List<string> { Constants.Notification.EVENT_LICENSE_CREATED },
    endpoint = "https://example.com/hook"
});
```

## 📖 Wiki

Visit NetLicensing [Wiki](https://netlicensing.io/wiki/) for setup and configuration tips, as well as examples on how to use licensing models.

## Links

- NetLicensing Website: [netlicensing.io](https://netlicensing.io)
- RESTful API: [https://netlicensing.io/wiki/restful-api](https://netlicensing.io/wiki/restful-api)
- GitHub Repo: [Labs64/NetLicensingClient-csharp](https://github.com/Labs64/NetLicensingClient-csharp)
