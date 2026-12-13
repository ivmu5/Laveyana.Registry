# Registry API

- ComponentId(string), Parse(string), TryParse(string?, out ComponentId), Value, IsValid, MaximumLength, ordinal equality. Default is invalid; Value throws, ToString returns empty; JSON serialization rejects default. Nonempty dot-separated segments allow lowercase ASCII letters, digits and hyphens, preserving scaffold grammar (including hyphen-only segments). No normalization.
- ComponentDescriptor retains its positional constructor and deconstruction. Added init-only NuGetPackageId, License, DefaultBranch, Platforms (ImmutableArray<PlatformMetadata>), ProposedEndpointName; computed ReadmeUrl and ReleasesUrl. Legacy WindowsExecutable retained. PlatformMetadata(Platform, Executable?, ApplicationId?, Architecture?) describes declared build targets, not runtime state. No platform entries means unknown/not declared, not incompatibility. GetPlatform(ComponentPlatform) returns the declared entry, filling the Windows executable from legacy metadata when needed; Filter uses the same rule. RepositorySlug returns a validated GitHub owner/repository or null.
- Registry.Applications.{LavHub,LavPulse,LavOSC}, Services.LavHubAgent, Libraries.{MauiUI,Registry,Contracts,Security,Authorization,IPC}. All, Find, TryFind, Filter(kind?, category?, platform?, status?). Order is now ordinal ID.
- ComponentCatalog(IEnumerable<ComponentDescriptor> extensions), All, Find, TryFind, Filter: independent immutable snapshot, includes official entries, rejects duplicate IDs, invalid metadata and official overrides. No mutable global registration.
- JSON ComponentId is a string (including dictionary keys); previous implicit object serialization is not accepted. Use wire string and TryParse at inter-library boundaries. Operation keys and schema ownership remain Contracts.
- GitHub links: HTTPS, simple owner/repository and branch segments; unsupported URL/branch forms return null. IconUrl is metadata only, never fetched by Registry.

## LavHub migration example (not applied to LavHub)

LavHub currently defines AppSpec(string Name, string Repository, string Executable, string Description) in Installer.cs. Preserve its two explicitly supported install targets; do not install LavHub itself or automatically admit new catalog entries. The localized description remains a UI concern.

```csharp
using Laveyana.Registry;

static AppSpec ToAppSpec(ComponentDescriptor app, string description)
{
    if (app.Kind != ComponentKind.Application || app.Status != ComponentStatus.Existing ||
        app.RepositorySlug is not { } repository ||
        app.GetPlatform(ComponentPlatform.Windows)?.Executable is not { } executable)
        throw new InvalidOperationException("Unsupported installer target.");
    return new AppSpec(app.Name, repository, executable, description);
}

AppSpec[] catalog =
[
    ToAppSpec(Registry.Applications.LavPulse, "Музыкальный плеер и анализатор"),
    ToAppSpec(Registry.Applications.LavOSC, "Модульный приёмник OSC")
];
```

For CatalogFilter and AppIcons, map the supported AppSpec.Repository values back to the selected descriptors via RepositorySlug and compare Category or read IconUrl. Keep favorites and install paths keyed by the existing repository slug until a separate migration can preserve persisted state. AppReadme's allowlist and asset verification remain in LavHub; Registry metadata does not grant installation trust. Never treat ProposedEndpointName as a real pipe or a credential.

## Validation and consumer responsibilities

A catalog accepts Windows executable names only as plain .exe filenames (case-insensitive extension), without paths, alternate streams, control characters, invalid Windows filename characters or reserved device names. Validation occurs at catalog construction, not on every freely created descriptor record. Consumers must still resolve executable paths inside their own trusted installation directory and validate downloaded packages; Registry never grants execution permission. RepositorySlug is a GitHub path string, not a trust decision. Third-party metadata can use other HTTPS repositories, but derived GitHub links then return null. Platform filtering is by declared targets only. Record equality is not a wire/schema equality guarantee; compare ComponentId for logical identity. Hash codes are process-local, not persisted identifiers.
