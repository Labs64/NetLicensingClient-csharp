---
name: data-checks
description: Use when a question about the NetLicensing C# client needs real API behaviour or data - how to query the NetLicensing API and the public demo account safely.
---

# Data checks: NetLicensing API

## Environments

- Production API: `https://go.netlicensing.io/core/v2/rest`. It is the only environment.
- The public demo account (username `demo`, password `demo`) is shared by everyone, including other clients'
  CI. Use it for live checks. Vendor accounts need the vendor's own credentials: ask the user to run the query,
  never to paste credentials into the chat.
- The schema is the OpenAPI spec: https://netlicensing.io/NetLicensing-API/v2.x/netlicensing.yaml. Responses
  are a generic envelope: items with a `type` and name/value `property` lists.

## Rules

- Reads (GET) are free to run. Use `-H 'Accept: application/json'` for easier parsing, and the default XML when
  the question is about what the client parses or about signatures.
- Writes only with numbers you generate (for example `DEMO-REVIEW-<random>`), and delete them in the same
  session. Never delete or change an entity you did not create.
- Fixtures other checks rely on; do not change them:
  - product `DEMO-PKJFLJW26`: Discount modules with promo code `aaa`; licensee auto-create is off, so create a
    licensee before validating against it;
  - product module `G36QQNFV-DEMO`: PricingTable licensing model.
- To test signed responses, create an `APIKEY` token with a freshly generated private key, use it, and delete
  it. An API key's `fingerprint` property is the MD5 of the private key text exactly as sent, which identifies
  keys registered with a given key.

## Pitfalls

- A missing entity answers 400 (`NotFoundException`), not 404.
- Some errors are HTML (pricing table for the wrong licensing model). An `Accept` with both HTML and XML can
  give 404.
- Lists return at most 100 items: page with `filter=page=<n>;items=100`.
- Entity numbers: letters, digits and `@ + & $ : . - _` only; the server rejects `%` although its message lists it.
- Reports return each data series as one JSON array in a `data` property.

## Reporting a result

Say what the query showed and that it holds for the demo account at query time; other users change it
constantly. Name the request (method, path, filter) so it can be repeated.
