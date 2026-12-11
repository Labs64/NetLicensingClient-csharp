---
name: review-checklist
description: Use when reviewing a change to the NetLicensing C# client (NetLicensingClient-csharp) - lists its risk areas, compatibility promises and recurring defects to check in every review.
---

# Review checklist: NetLicensing C# client

The source of truth for the API is the OpenAPI spec:
https://netlicensing.io/NetLicensing-API/v2.x/netlicensing.yaml (a local checkout may sit at
`../NetLicensing-API/v2.x/netlicensing.yaml`). Check names, paths, enum values and error ids against it,
not against memory or another client.

## Security model

- `Context.securityMode` decides the credentials: `BASIC_AUTHENTICATION` (vendor username and password, full
  account access), `APIKEY_IDENTIFICATION` (user `apiKey`, the key as password) or `ANONYMOUS_IDENTIFICATION`
  (none). Credentials are set per request; the shared `HttpClient` of the async path must never carry them.
- API key roles, lowest first: `ROLE_APIKEY_LICENSEE` (default: validate, transfer, shop token),
  `ANALYTICS`, `OPERATION`, `MAINTENANCE`, `ADMIN`. A role that may not call an operation gets 403.
- Response signatures: NetLicensing signs only licensee validate responses (XML-DSig). The client checks them
  when the context has both `publicKey` and `apiKey`, and only for paths ending in `/validate`.
  `validateOffline` always checks. A change that widens or narrows this scope is a security decision.
- Never commit private keys or real API keys. The demo generates its key pair at run time.

## Compatibility promises

- Targets `netstandard2.0`, `net462` and `net8.0`. A dependency that drops one of them is a blocker:
  `System.Security.Cryptography.Xml` stays on 10.0.x because 11.x drops net8.0. Dependabot proposes 11.x; reject it.
- `dotnet pack` runs package validation against `PackageValidationBaselineVersion`. After each release, raise
  the baseline to that release. A change that needs a suppression file breaks binary compatibility.
- Public names keep the client's Java-style lowercase (`get`, `list`, `licenseeProperties`). New API follows it.
- Blocking methods stay on `HttpWebRequest` and report network errors with `WebException` as `InnerException`;
  async methods use the shared `HttpClient` and report `HttpRequestException` or `TimeoutException`.
  Every failure reaches the caller as `NetLicensingException` (README promise). A blocking method must not wrap
  the async path.
- Blocking `list` methods return `List<T>` (a `Page<T>` at run time); `listAsync` returns `Page<T>`.
- Any change a caller can observe goes into the GitHub release notes under "Behaviour change".

## API contracts that are easy to get wrong

- A missing entity is HTTP 400 with `errorId` `NotFoundException`, not 404.
- Some errors are HTML, not XML: the pricing table for a module with another licensing model answers 400 with an
  HTML page, so `errorId` is null. Do not document error ids that were not seen in a response.
- Lists return at most 100 items; paging is in the filter (`page`, `items`).
- Every value in a request path (entity numbers, promo codes, report names) goes through `Utilities.pathSegment`,
  which escapes it and refuses empty, `.` and `..`. The server's character rules do not protect the client: an
  unescaped `?`, `#` or `/` changes which resource is called.

## Release

- Version lives in two places that must match: `PackageVersion` in `NetLicensingClient/NetLicensingClient.csproj`
  and `Constants.NETLICENSING_VERSION`.
- The release is started by hand on master (`netlicensing-csharp-release.yml`, Trusted Publishing, package owner
  `labs64.com`). It runs CI, publishes to NuGet and creates the GitHub release.
- Release notes are GitHub releases, tagged with the plain version (`2.7.1`). There is no CHANGELOG.md.

## Recurring defects

- An exception other than `NetLicensingException` escapes: XmlSerializer's `InvalidOperationException`,
  `CryptographicException` from `SignatureUtils`. Example: 2.7.0 broke every call of a context with a public key.
- Sync and async paths drift apart: one reads the error body, the other does not.
- Docs claim behaviour the API does not show (error ids, "every method").
- Mixed file encodings: some files have a BOM or CRLF. An edit must keep each file's own encoding and line
  endings, or the diff shows whole-file changes.
