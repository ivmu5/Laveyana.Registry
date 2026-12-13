using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;

namespace Laveyana.Registry;

/// <summary>Immutable snapshot with official entries and optional third-party entries.</summary>
public sealed class ComponentCatalog
{
    private readonly FrozenDictionary<ComponentId, ComponentDescriptor> byId;
    public IReadOnlyList<ComponentDescriptor> All { get; }

    /// <summary>Creates a separate snapshot, rejecting duplicate or official IDs.</summary>
    public ComponentCatalog(IEnumerable<ComponentDescriptor> extensions)
        : this(Registry.All.Concat(extensions ?? throw new ArgumentNullException(nameof(extensions))), true) { }

    internal static ComponentCatalog CreateOfficial(IEnumerable<ComponentDescriptor> entries) => new(entries, true);

    private ComponentCatalog(IEnumerable<ComponentDescriptor> entries, bool _)
    {
        var index = new Dictionary<ComponentId, ComponentDescriptor>();
        foreach (var descriptor in entries)
        {
            Validate(descriptor);
            if (!index.TryAdd(descriptor.Id, descriptor))
                throw new ArgumentException($"Duplicate component ID: {descriptor.Id}.", nameof(entries));
        }
        byId = index.ToFrozenDictionary();
        All = Array.AsReadOnly(index.Values.OrderBy(x => x.Id.Value, StringComparer.Ordinal).ToArray());
    }

    public ComponentDescriptor? Find(ComponentId id) => id.IsValid && byId.TryGetValue(id, out var value) ? value : null;

    public bool TryFind(ComponentId id, [NotNullWhen(true)] out ComponentDescriptor? descriptor)
    {
        descriptor = Find(id);
        return descriptor is not null;
    }

    public IReadOnlyList<ComponentDescriptor> Filter(ComponentKind? kind = null, ComponentCategory? category = null,
        ComponentPlatform? platform = null, ComponentStatus? status = null) =>
        kind is null && category is null && platform is null && status is null ? All :
        Array.AsReadOnly(All.Where(x =>
            (kind is null || x.Kind == kind) &&
            (category is null || x.Category == category) &&
            (platform is null || x.GetPlatform(platform.Value) is not null) &&
            (status is null || x.Status == status)).ToArray());

    private static void Validate(ComponentDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        if (!descriptor.Id.IsValid || string.IsNullOrWhiteSpace(descriptor.Name) ||
            !Enum.IsDefined(descriptor.Kind) || descriptor.Kind == ComponentKind.Unknown ||
            !Enum.IsDefined(descriptor.Status) || descriptor.Status == ComponentStatus.Unknown ||
            !Enum.IsDefined(descriptor.Category) || descriptor.Platforms.IsDefault)
            throw new ArgumentException("Invalid component descriptor.", nameof(descriptor));

        if (descriptor.Kind == ComponentKind.Library && descriptor.ProposedEndpointName is not null)
            throw new ArgumentException("Libraries cannot advertise standalone endpoint names.", nameof(descriptor));
        if (descriptor.WindowsExecutable is not null && string.IsNullOrWhiteSpace(descriptor.WindowsExecutable))
            throw new ArgumentException("Windows executable must be nonempty or null.", nameof(descriptor));

        var seen = new HashSet<ComponentPlatform>();
        foreach (var platform in descriptor.Platforms)
        {
            if (platform is null || !Enum.IsDefined(platform.Platform) || platform.Platform == ComponentPlatform.Unknown ||
                !seen.Add(platform.Platform) ||
                (platform.Executable is not null && string.IsNullOrWhiteSpace(platform.Executable)))
                throw new ArgumentException("Invalid or duplicate platform metadata.", nameof(descriptor));
        }
        var windows = descriptor.Platforms.FirstOrDefault(p => p.Platform == ComponentPlatform.Windows);
        if (windows?.Executable is not null && descriptor.WindowsExecutable is not null &&
            !string.Equals(windows.Executable, descriptor.WindowsExecutable, StringComparison.Ordinal))
            throw new ArgumentException("Conflicting Windows executable metadata.", nameof(descriptor));

        foreach (var url in new[] { descriptor.RepositoryUrl, descriptor.IconUrl })
            if (url is not null && (!url.IsAbsoluteUri || url.Scheme != Uri.UriSchemeHttps || url.UserInfo.Length != 0))
                throw new ArgumentException("Metadata URLs must be absolute HTTPS URLs without credentials.", nameof(descriptor));
    }
}
