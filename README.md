# Laveyana.Registry

English | [Русский](README.ru.md)

Typed component identifiers and a static catalog of the Laveyana ecosystem.

## Status

Initial scaffold, not production-ready. No MAUI, network services or other Laveyana packages required. Cross-library dependencies will be added after API agreement. Build and execution of checks are not yet verified.

Immutable component IDs, component kinds, repository metadata, and a read-only catalog. IDs describe logical components, not authenticated processes or operating-system package IDs.

## Build and checks

Requires the .NET 10 SDK. Checks are a dependency-free console project; a nonzero exit code indicates failure. GitHub Actions builds on Windows and Linux, runs checks and retains NuGet packages as artifacts. Publishing to NuGet.org is not enabled.

```sh
dotnet restore Laveyana.Registry.slnx
dotnet build Laveyana.Registry.slnx -c Release --no-restore
dotnet run --project tests/Laveyana.Registry.Checks -c Release --no-build
dotnet pack src/Laveyana.Registry -c Release --no-build -o artifacts/packages
```

## API example

```csharp
using Laveyana.Registry;

var app = Registry.Applications.LavPulse;
Console.WriteLine(app.Id);
Console.WriteLine(app.ReleasesUrl);
```

## Structure

```text
src/Laveyana.Registry/
tests/Laveyana.Registry.Checks/
.github/workflows/verify.yml
Directory.Build.props
Laveyana.Registry.slnx
```

## Next steps

Verify platform-specific metadata, add extensible third-party catalog sources and localization. Keep installed versions, presence, trusted keys and live permissions outside the static catalog.

## License

[MIT](LICENSE). This license applies to this library, not the end-user applications.
