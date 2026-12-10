# Upgrade Plan

### Selected Strategy
**All-at-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: 1 project, targeting .NET 8, with a clear dependency structure and no assessed package or API compatibility issues.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | The assessment found one low-difficulty SDK-style project with no dependencies or API compatibility issues, so a single atomic upgrade avoids unnecessary multi-targeting or staging. |

## Projects

- `Sicherheitsfreigabe.csproj` — SDK-style console application, currently targeting `net8.0`; no package dependencies or API compatibility incidents were identified.

### 01-net10-upgrade: Upgrade Sicherheitsfreigabe to .NET 10

Upgrade the `Sicherheitsfreigabe.csproj` project in the requested folder from `net8.0` to `net10.0`. The assessment identified one low-difficulty SDK-style project, no NuGet dependencies, and no API compatibility incidents. Before editing, verify that the .NET 10 SDK is available and that the solution's build configuration is compatible; then address any compilation issues directly related to the target-framework change.

Keep the upgrade atomic: restore and build the full `Sicherheitsfreigabe.sln`, and run the applicable existing test suite. Do not add package or modernization work not required by the framework upgrade.

**Done when**: `Sicherheitsfreigabe.csproj` targets `net10.0`, restore and the full solution build succeed without errors, and applicable existing tests pass.
