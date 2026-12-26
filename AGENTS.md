# RateSpec Development Guide

## Navigation

- `src/KeelMatrix.RateSpec` contains the shipping public API and package metadata.
- `tests/KeelMatrix.RateSpec.Tests` contains in-memory ASP.NET Core behavior coverage.
- `smoke/RateSpec.ConsumerSmoke` validates the built package through `PackageReference`.
- `docs/behavior-guide.md` is the consumer behavior contract; `docs/DEV.md` is the local validation guide.
- `keelmatrix.website.json` declares package classification; `scripts/Validate-WebsiteMetadata.ps1` checks it against evaluated source and built package metadata.
- `artifacts/` is disposable local package and build output and is ignored by Git.

## Invariants

- The shipping package targets `net8.0` only because it validates the current ASP.NET Core rate-limiting API surface.
- RateSpec is a bounded behavior verifier, not a limiter, load tester, retry helper, or distributed-coordination client.
- Verification is sequential by default, cancellation-aware, and never uses wall-clock sleeps for replenishment.
- Request factories own endpoint and partition details. Diagnostics and results never include request URLs, headers, partition values, response bodies, or raw exceptions.
- The package performs no hidden external HTTP call for verification. Only the test and smoke hosts compile `build/OfflineTelemetry.cs` to disable telemetry at startup. Direct `dotnet test` needs no environment setup or prebuilt package.
- The root `icon.png` is supplied separately. The conditional pack item resolves it when present; verify dimensions and hashes read-only, without creating, copying, or modifying the file.

## Validation

Start with the matching test, then use the full `pwsh -NoProfile -File ./scripts/Validate-Local.ps1` gate described in `docs/DEV.md`. Do not modify unrelated repositories.
