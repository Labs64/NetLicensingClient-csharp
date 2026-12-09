<a href="https://netlicensing.io"><img src="https://netlicensing.io/img/netlicensing-stage-twitter.jpg" alt="Innovative License Management Solution"></a>

# [Labs64 NetLicensing](https://netlicensing.io) Client (C#)

[![NetLicensing C# Client - CI](https://github.com/Labs64/NetLicensingClient-csharp/workflows/NetLicensing%20C%23%20Client%20-%20CI/badge.svg)](https://github.com/Labs64/NetLicensingClient-csharp/actions?query=workflow%3A%22NetLicensing+C%23+Client+-+CI%22)
[![Nuget](https://img.shields.io/nuget/v/NetLicensingClient-csharp)](https://www.nuget.org/packages/NetLicensingClient-csharp/)
[![Nuget Downloads](https://img.shields.io/nuget/dt/NetLicensingClient-csharp)](https://www.nuget.org/stats/packages/NetLicensingClient-csharp?groupby=Version)
[![Apache License 2.0](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://github.com/Labs64/NetLicensingClient-csharp/blob/master/LICENSE)
[![📖 Documentation](https://img.shields.io/badge/📖%20Documentation-Wiki-AB6543.svg)](https://netlicensing.io/wiki/restful-api)

C# wrapper for Labs64 NetLicensing [RESTful API](https://netlicensing.io/wiki/restful-api)

# 📖 Documentation

Visit NetLicensing [Wiki](https://netlicensing.io/wiki/) for setup and configuration tips, as well as examples on how to use licensing models.

# Quick Start

## Installation

The recommended way to get started using [`NetLicensingClient-csharp`](https://www.nuget.org/packages/NetLicensingClient-csharp/) in your project is with a dependency management system – the snippets below can be copied and pasted into your build configuration.

**Package Manager:**
```sh
PM> Install-Package NetLicensingClient-csharp -Version x.y.z
```

**.NET CLI:**
```sh
> dotnet add package NetLicensingClient-csharp --version x.y.z
```

**PackageReference:**
```xml
<PackageReference Include="NetLicensingClient-csharp" Version="x.y.z" />
```

**Paket CLI:**
```sh
> paket add NetLicensingClient-csharp --version x.y.z
```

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

# How to Contribute

Everyone is welcome to contribute to this project!
Feel free to contribute with pull requests, bug reports or enhancement suggestions.

# Bugs and Feedback

For bugs, questions and discussions please use the [GitHub Issues](https://github.com/Labs64/NetLicensingClient-csharp/issues).

# Links

- NetLicensing Website: [netlicensing.io](https://netlicensing.io)
- RESTful API: [https://netlicensing.io/wiki/restful-api](https://netlicensing.io/wiki/restful-api)
- GitHub Repo: [Labs64/NetLicensingClient-csharp](https://github.com/Labs64/NetLicensingClient-csharp)
