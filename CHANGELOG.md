# Changelog

## 2.7.0

Code written for 2.6.x compiles without changes. Check the behaviour changes below before upgrading.

### New

- Every service method has an `...Async` version that takes a `CancellationToken`.
- `BundleService` and `NotificationService`.
- `ProductService.resolveDiscount`, `TransactionService.sendOrderConfirmation`, `UtilityService.listCountries`,
  `UtilityService.listCurrencies`, `LicensingModelService.renderPricingTable` and `ReportingService.getReport`.
- `ValidationService.retrieveValidationFile` returns the signed validation response for `validateOffline`.
- `ValidationParameters.setDryRun`.
- `LicenseService.delete` with `forceCascade`, and `PaymentMethodService.list` with a filter.
- Lists are returned as `Page<T>` with `pageNumber`, `totalPages`, `totalItems` and `hasNext`.
- `NetLicensingException.statusCode` and `NetLicensingException.errorId`.
- Constants for the values the API defines: license types, time volume periods, currencies, API key roles,
  transaction states and sources, payment methods, token types, report names, and the `Discount` licensing model.
- Target `net8.0` in addition to `netstandard2.0` and `net462`. The package includes symbols and XML documentation.

### Changed

- `LicenseService.update` sends the `transactionNumber` argument. It was ignored before.
- An error response that is not NetLicensing XML, such as a proxy's error page, throws `NetLicensingException` with
  the body in the message. It threw `NotSupportedException` before.
- When an error response carries no message, the exception message names the HTTP status, for example `HTTP 401`.
- `Portable.BouncyCastle` is replaced by `BouncyCastle.Cryptography`. If your application references
  `Portable.BouncyCastle` directly, remove that reference or you may get duplicate type errors.
- Dependencies updated to current versions.
