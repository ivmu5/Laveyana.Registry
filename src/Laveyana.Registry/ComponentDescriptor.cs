namespace Laveyana.Registry;

public enum ComponentKind { Unknown = 0, Application, Service, Library, Module }
public enum ComponentStatus { Unknown = 0, Existing, Planned }
public enum ComponentCategory { Other = 0, Music, Control, Management, Infrastructure }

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
    public Uri? ReleasesUrl => RepositoryUrl is null ? null : new Uri(RepositoryUrl.AbsoluteUri.TrimEnd('/') + "/releases");
}
