---
name: build-and-test
description: Use when building or testing a commit of the NetLicensing C# client (NetLicensingClient-csharp) in isolation - toolchain, commands, test filters and what needs permission.
---

# Build and test: NetLicensing C# client

## Isolate the commit

`git worktree add --detach <dir> <sha>` works: the repository has no checkout filters or encrypted paths.
Remove the worktree afterwards with `git worktree remove <dir>`.

## Toolchain

- The tests target `net10.0`, so a .NET 10 SDK is required. It also builds the library's `net462` and
  `netstandard2.0` targets on macOS and Linux.
- If `dotnet` is missing, install an SDK into the session scratchpad and point `DOTNET_ROOT` at it:

      curl -sSL https://dot.net/v1/dotnet-install.sh -o <scratchpad>/dotnet-install.sh
      bash <scratchpad>/dotnet-install.sh --channel 10.0 --install-dir <scratchpad>/sdk --no-path
      export DOTNET_ROOT=<scratchpad>/sdk; alias dotnet=<scratchpad>/sdk/dotnet

  The scratchpad can be cleaned between sessions; reinstall when `dotnet` is gone.

## Commands

Run from the repository root, as CI does (`.github/workflows/netlicensing-csharp-ci.yml`):

    dotnet build -c Release
    dotnet test NetLicensingClient.Tests -c Release --no-build
    dotnet test NetLicensingClient.Tests -c Release --filter "FullyQualifiedName~ErrorHandlingTests"
    dotnet test NetLicensingClient.Tests -c Release -p:CollectCoverage=true -p:Threshold=90 -p:ThresholdType=line
    dotnet pack NetLicensingClient/NetLicensingClient.csproj -c Release --no-build -o <scratchpad>/pkg

- The tests need no network and no credentials: `FakeServer` (HttpListener on localhost) records requests and
  returns canned XML. It can answer with a status, a delay, a 401 challenge, or chunked (`Chunked = true`).
- `dotnet pack` downloads the baseline package from nuget.org for package validation; it needs network.
- The full suite takes about a second; there are no slow or flaky suites.
- Fixtures live in `NetLicensingClient.Tests/Fixtures`: a signed validation file and the public keys that do and
  do not match it. There is no private key in the repository.

## Ask first

- `dotnet run --project NetLicensingClient-demo` creates and deletes products, licensees and tokens on the
  shared public demo account (CI runs it too). Say so before running it; see the data-checks skill.
- The release workflow publishes to NuGet and creates a public tag and release.

## Clean up

Build output goes to `bin/` and `obj/` (git-ignored). After a run in a worktree, remove the worktree and
check that `git status` in the user's checkout is unchanged.
