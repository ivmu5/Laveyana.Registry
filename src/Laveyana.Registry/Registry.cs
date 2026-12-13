namespace Laveyana.Registry;

/// <summary>Known ecosystem entries; not a runtime discovery or trust database.</summary>
public static class Registry
{
    public static class Applications
    {
        public static ComponentDescriptor LavHub { get; } = App("lavhub", "LavHub", ComponentCategory.Management, "Laveyana.LavHub.exe");
        public static ComponentDescriptor LavPulse { get; } = App("lavpulse", "LavPulse", ComponentCategory.Music, "Laveyana.LavPulse.exe");
        public static ComponentDescriptor LavOSC { get; } = App("lavosc", "LavOSC", ComponentCategory.Control, "Laveyana.LavOSC.exe");
    }

    public static class Services
    {
        public static ComponentDescriptor LavHubAgent { get; } = new(new("com.laveyana.lavhub.agent"),
            "LavHub.Agent", ComponentKind.Service, ComponentStatus.Planned, ComponentCategory.Infrastructure,
            Repo("LavHub"));
    }

    public static class Libraries
    {
        public static ComponentDescriptor MauiUI { get; } = Library("maui.ui", "Laveyana.Maui.UI", ComponentStatus.Existing);
        public static ComponentDescriptor Registry { get; } = Library("registry", "Laveyana.Registry", ComponentStatus.Planned);
        public static ComponentDescriptor Contracts { get; } = Library("contracts", "Laveyana.Contracts", ComponentStatus.Planned);
        public static ComponentDescriptor Security { get; } = Library("security", "Laveyana.Security", ComponentStatus.Planned);
        public static ComponentDescriptor Authorization { get; } = Library("authorization", "Laveyana.Authorization", ComponentStatus.Planned);
        public static ComponentDescriptor IPC { get; } = Library("ipc", "Laveyana.IPC", ComponentStatus.Planned);
    }

    // Keep aggregation separate from the descriptor factories so accessing a
    // nested catalog first cannot trigger circular static initialization.
    private static class Catalog
    {
        internal static readonly IReadOnlyList<ComponentDescriptor> Entries = Array.AsReadOnly(new[]
        {
            Applications.LavHub, Applications.LavPulse, Applications.LavOSC, Services.LavHubAgent,
            Libraries.MauiUI, Libraries.Registry, Libraries.Contracts, Libraries.Security, Libraries.Authorization, Libraries.IPC
        });
    }

    public static IReadOnlyList<ComponentDescriptor> All => Catalog.Entries;
    public static ComponentDescriptor? Find(ComponentId id) => All.FirstOrDefault(entry => entry.Id == id);

    private static Uri Repo(string name) => new("https://github.com/ivmu5/" + name);
    private static ComponentDescriptor App(string id, string name, ComponentCategory category, string executable) =>
        new(new("com.laveyana." + id), name, ComponentKind.Application, ComponentStatus.Existing, category, Repo(name), executable);
    private static ComponentDescriptor Library(string id, string name, ComponentStatus status) =>
        new(new("com.laveyana." + id), name, ComponentKind.Library, status, ComponentCategory.Infrastructure, Repo(name));
}
