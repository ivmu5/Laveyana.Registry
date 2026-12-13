using System.Collections.Immutable;

namespace Laveyana.Registry;

public enum ComponentKind { Unknown = 0, Application, Service, Library, Module }
public enum ComponentStatus { Unknown = 0, Existing, Planned }
public enum ComponentCategory { Other = 0, Music, Control, Management, Infrastructure }
public enum ComponentPlatform { Unknown = 0, Windows, Android, Linux, IOS, MacCatalyst }

/// <summary>Declared build target metadata, not evidence that a package is installed or available.</summary>
public sealed record PlatformMetadata(ComponentPlatform Platform, string? Executable = null,
    string? ApplicationId = null, string? Architecture = null);

/// <summary>Static metadata. Planned entries do not imply availability.</summary>
public sealed record ComponentDescriptor(
    ComponentId Id,
    string Name,
    ComponentKind Kind,
    ComponentStatus Status,
    ComponentCategory Category,
    Uri? RepositoryUrl = null,
    string? WindowsExecutable = null,
    Uri? IconUrl = null)
{
    public string? NuGetPackageId { get; init; }
    public string? License { get; init; }
    public string? DefaultBranch { get; init; }
    public ImmutableArray<PlatformMetadata> Platforms { get; init; } = ImmutableArray<PlatformMetadata>.Empty;

    /// <summary>Logical naming hint only; not a bound endpoint or authentication claim.</summary>
    public string? ProposedEndpointName { get; init; }

    public Uri? ReleasesUrl => RepositoryLinks.Create(RepositoryUrl, "releases");
    public Uri? ReadmeUrl => RepositoryLinks.CreateReadme(RepositoryUrl, DefaultBranch);
}
