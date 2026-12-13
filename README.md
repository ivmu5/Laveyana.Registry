# Laveyana.Registry

English | [Русский](README.ru.md)

Typed logical IDs and an offline, immutable component catalog for Laveyana applications and libraries. No MAUI, network access or other Laveyana dependencies.

## Usage

```csharp
using Laveyana.Registry;

var app = Registry.Applications.LavPulse;
Console.WriteLine(app.Id);
Console.WriteLine(app.ReleasesUrl);
var androidApps = Registry.Filter(kind: ComponentKind.Application, platform: ComponentPlatform.Android);
if (ComponentId.TryParse("com.laveyana.lavpulse", out var id))
    Console.WriteLine(Registry.Find(id)?.Name);
```

IDs are lowercase ASCII strings, at most 128 characters; JSON uses a string. Catalog extensions use a separate immutable ComponentCatalog and cannot replace official entries. See [API](docs/API/Registry.md).

## Status and limitations

Release candidate source, not a published release. Metadata describes declared targets, not installed software, live capabilities or authenticated processes. Planned entries and package IDs do not imply availability. Missing metadata stays null. No automatic downloads. See [integration handoff](docs/integration/HANDOFF.md).

## Build and checks

.NET 10 SDK required. CI runs the dependency-free console checks and packs on Windows and Linux.

```sh
dotnet restore Laveyana.Registry.slnx
dotnet build Laveyana.Registry.slnx -c Release --no-restore
dotnet run --project tests/Laveyana.Registry.Checks -c Release --no-build
dotnet pack src/Laveyana.Registry -c Release --no-build -o artifacts/packages
```

[MIT](LICENSE) applies to this library, not the catalogued applications.

Package smoke check (PowerShell 7): `pwsh -File tests/PackageSmoke/Verify-Package.ps1 -PackageDirectory artifacts/packages`. Runs against the packed artifact using an isolated local feed, not a project reference.
