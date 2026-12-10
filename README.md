<a href="https://netlicensing.io"><img src="https://netlicensing.io/img/netlicensing-stage-twitter.jpg" alt="Labs64 NetLicensing"></a>

# NetLicensing Client for C#

Official C# client, built for [Labs64 NetLicensing](https://netlicensing.io).

[![CI](https://github.com/Labs64/NetLicensingClient-csharp/actions/workflows/netlicensing-csharp-ci.yml/badge.svg?branch=master)](https://github.com/Labs64/NetLicensingClient-csharp/actions/workflows/netlicensing-csharp-ci.yml)
[![NuGet](https://img.shields.io/nuget/v/NetLicensingClient-csharp)](https://www.nuget.org/packages/NetLicensingClient-csharp/)
[![Downloads](https://img.shields.io/nuget/dt/NetLicensingClient-csharp)](https://www.nuget.org/packages/NetLicensingClient-csharp/)
[![License](https://img.shields.io/badge/License-Apache%202.0-blue.svg)](https://github.com/Labs64/NetLicensingClient-csharp/blob/master/LICENSE)
[![Wiki](https://img.shields.io/badge/Documentation-Wiki-AB6543.svg)](https://netlicensing.io/wiki/)

Validate licenses in your application, and manage products, customers and licenses from your backend. Runs on .NET 8+, .NET Standard 2.0 and .NET Framework 4.6.2+.

## Install

```sh
dotnet add package NetLicensingClient-csharp
```

## Quickstart

Check whether a customer may use your product:

```csharp
using System;
using NetLicensingClient;
using NetLicensingClient.Entities;

var context = new Context
{
    securityMode = SecurityMode.APIKEY_IDENTIFICATION,
    apiKey = "YOUR_API_KEY"
};

var parameters = new ValidationParameters();
parameters.setProductNumber("P001");

ValidationResult result = await LicenseeService.validateAsync(context, "customer-42", parameters);

Composition module = result.getProductModuleValidation("M001");
bool licensed = module.properties.ContainsKey("valid") && module["valid"].value == "true";
Console.WriteLine($"licensed: {licensed}");
```

Replace `YOUR_API_KEY` with an [API key](https://netlicensing.io/wiki/security) (use the role `ROLE_APIKEY_LICENSEE` in software you ship), `P001` with your product number and `M001` with your product module number. `customer-42` is your own ID for the customer.

## Documentation

| Read | For |
|---|---|
| [C# guide](https://netlicensing.io/wiki/dotnet-software-licensing) | setup, model parameters, errors, signed responses |
| [Licensing models](https://netlicensing.io/wiki/licensing-models) | Try & Buy, Subscription, Floating, Node-Locked and more |
| [Security](https://netlicensing.io/wiki/security) | API keys and roles |
| [Offline validation](https://netlicensing.io/wiki/offline-license-validation) | keep licensing without a connection |
| [REST API](https://netlicensing.io/wiki/restful-api) | every operation and field |
| [Demo app](https://github.com/Labs64/NetLicensingClient-csharp/tree/master/NetLicensingClient-demo) | a full round trip |

Found a bug or missing something? [Open an issue](https://github.com/Labs64/NetLicensingClient-csharp/issues). Pull requests are welcome.

## License

[Apache License 2.0](https://github.com/Labs64/NetLicensingClient-csharp/blob/master/LICENSE)
