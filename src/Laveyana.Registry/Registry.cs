using System.Diagnostics.CodeAnalysis;

namespace Laveyana.Registry;

/// <summary>Known ecosystem entries; not a runtime discovery or trust database.</summary>
public static class Registry
{
    public static class Applications
    {
        public static ComponentDescriptor LavHub { get; } = App("lavhub", "LavHub", ComponentCategory.Management,
            "Laveyana.LavHub.exe", "LavHub Noncommercial Source License 1.0", null,
            new PlatformMetadata(ComponentPlatform.Windows, "Laveyana.LavHub.exe", Architecture: "x64"));

        public static ComponentDescriptor LavPulse { get; } = App("lavpulse", "LavPulse", ComponentCategory.Music,
            "Laveyana.LavPulse.exe", "LavPulse Noncommercial Source License 1.0", "samples/LavPulse/Resources/AppIcon/appicon_mark.png",
            new PlatformMetadata(ComponentPlatform.Windows, "Laveyana.LavPulse.exe", Architecture: "x64"),
            new PlatformMetadata(ComponentPlatform.Android, ApplicationId: "com.laveyana.lavpulse.mixer"),
            new PlatformMetadata(ComponentPlatform.IOS, ApplicationId: "com.laveyana.lavpulse.mixer"),
            new PlatformMetadata(ComponentPlatform.MacCatalyst, ApplicationId: "com.laveyana.lavpulse.mixer"));

        public static ComponentDescriptor LavOSC { get; } = App("lavosc", "LavOSC", ComponentCategory.Control,
            "Laveyana.LavOSC.exe", "MIT", "src/LavOSC/Resources/AppIcon/lavosc.ico",
            new PlatformMetadata(ComponentPlatform.Windows, "Laveyana.LavOSC.exe", Architecture: "x64"));
    }

    public static class Services
    {
        public static ComponentDescriptor LavHubAgent { get; } = new(new("com.laveyana.lavhub.agent"),
            "LavHub.Agent", ComponentKind.Service, ComponentStatus.Planned, ComponentCategory.Infrastructure,
            Repo("LavHub"))
        {
            DefaultBranch = "master",
            ProposedEndpointName = "com.laveyana.lavhub.agent"
        };
    }

    public static class Libraries
    {
        public static ComponentDescriptor MauiUI { get; } = Library("maui.ui", "Laveyana.Maui.UI", ComponentStatus.Existing);
        public static ComponentDescriptor Registry { get; } = Library("registry", "Laveyana.Registry", ComponentStatus.Existing);
        public static ComponentDescriptor Contracts { get; } = Library("contracts", "Laveyana.Contracts", ComponentStatus.Planned);
        public static ComponentDescriptor Security { get; } = Library("security", "Laveyana.Security", ComponentStatus.Existing);
        public static ComponentDescriptor Authorization { get; } = Library("authorization", "Laveyana.Authorization", ComponentStatus.Planned);
        public static ComponentDescriptor IPC { get; } = Library("ipc", "Laveyana.IPC", ComponentStatus.Planned);
    }

    // Aggregation must not run while nested descriptor factories are initializing.
    private static class Catalog
    {
        internal static readonly ComponentCatalog Instance = ComponentCatalog.CreateOfficial(new[]
        {
            Applications.LavHub, Applications.LavPulse, Applications.LavOSC, Services.LavHubAgent,
            Libraries.MauiUI, Libraries.Registry, Libraries.Contracts, Libraries.Security, Libraries.Authorization, Libraries.IPC
        });
    }

    public static IReadOnlyList<ComponentDescriptor> All => Catalog.Instance.All;
    public static ComponentDescriptor? Find(ComponentId id) => Catalog.Instance.Find(id);
    public static bool TryFind(ComponentId id, [NotNullWhen(true)] out ComponentDescriptor? descriptor) => Catalog.Instance.TryFind(id, out descriptor);
    public static IReadOnlyList<ComponentDescriptor> Filter(ComponentKind? kind = null, ComponentCategory? category = null,
        ComponentPlatform? platform = null, ComponentStatus? status = null) =>
        Catalog.Instance.Filter(kind, category, platform, status);

    private static Uri Repo(string name) => new("https://github.com/ivmu5/" + name);

    private static ComponentDescriptor App(string id, string name, ComponentCategory category, string executable,
        string license, string? icon, params PlatformMetadata[] platforms)
    {
        var componentId = new ComponentId("com.laveyana." + id);
        var repository = Repo(name);
        return new(componentId, name, ComponentKind.Application, ComponentStatus.Existing, category,
            repository, executable, icon is null ? null : RepositoryLinks.CreateRaw(repository, "master", icon))
        {
            DefaultBranch = "master",
            License = license,
            Platforms = System.Collections.Immutable.ImmutableArray.CreateRange(platforms),
            ProposedEndpointName = componentId.Value
        };
    }

    private static ComponentDescriptor Library(string id, string name, ComponentStatus status) =>
        new(new("com.laveyana." + id), name, ComponentKind.Library, status, ComponentCategory.Infrastructure, Repo(name))
        {
            DefaultBranch = "master",
            License = "MIT",
            NuGetPackageId = name
        };
}
