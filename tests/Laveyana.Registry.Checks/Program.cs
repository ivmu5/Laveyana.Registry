using System.Collections.Immutable;
using System.Text.Json;
using Laveyana.Registry;

// CI runs each cold-start mode in an independent process.
switch (args.Length == 0 ? "applications" : args[0])
{
    case "applications": Check(Registry.Applications.LavPulse is not null, "Applications first"); break;
    case "services": Check(Registry.Services.LavHubAgent is not null, "Services first"); break;
    case "libraries": Check(Registry.Libraries.Security is not null, "Libraries first"); break;
    case "catalog": Check(Registry.All.Count == 10, "Catalog first"); break;
    case "concurrent":
        Parallel.Invoke(
            () => Check(Registry.Applications.LavHub is not null, "Concurrent applications"),
            () => Check(Registry.Services.LavHubAgent is not null, "Concurrent services"),
            () => Check(Registry.Libraries.Security is not null, "Concurrent libraries"),
            () => Check(Registry.All.Count == 10, "Concurrent catalog"));
        break;
    default: throw new ArgumentException("Unknown cold-start mode.");
}

var first = Registry.Applications.LavPulse;
var entries = Registry.All;
Check(first is not null && entries.All(entry => entry is not null), "Nested-first initialization");
Check(entries.Select(entry => entry.Id).Distinct().Count() == entries.Count, "Unique component IDs");
string[] expectedOfficialIds =
[
    "com.laveyana.authorization", "com.laveyana.contracts", "com.laveyana.ipc",
    "com.laveyana.lavhub", "com.laveyana.lavhub.agent", "com.laveyana.lavosc",
    "com.laveyana.lavpulse", "com.laveyana.maui.ui", "com.laveyana.registry", "com.laveyana.security"
];
Check(expectedOfficialIds.All(id => Registry.Find(ComponentId.Parse(id)) is not null), "All original official IDs preserved");
Check(entries.Select(x => x.Id.Value).SequenceEqual(entries.Select(x => x.Id.Value).Order(StringComparer.Ordinal)), "Stable ordering");
Check(Registry.Find(first!.Id) == first, "Typed lookup");
Check(Registry.TryFind(first.Id, out var found) && found == first, "TryFind");
Check(Registry.Find(default) is null && Registry.Find(new("unknown.component")) is null, "Unknown lookup");
Check(first.ReleasesUrl?.AbsoluteUri == "https://github.com/ivmu5/LavPulse/releases", "Release URL");
Check(first.ReadmeUrl?.AbsoluteUri == "https://github.com/ivmu5/LavPulse/blob/master/README.md", "README URL");
Check(first.RepositorySlug == "ivmu5/LavPulse", "Repository slug");
Check(ReferenceEquals(Registry.Filter(), entries), "Unfiltered snapshot reuse");
Check(first.IconUrl?.Host == "raw.githubusercontent.com", "Raw icon");
Check(Registry.Applications.LavHub.IconUrl is null, "Unknown icon");
Check(Registry.Services.LavHubAgent.Status == ComponentStatus.Planned, "Agent marked planned");
Check(Registry.Libraries.Security.Status == ComponentStatus.Existing, "Existing Security");
Check(Registry.Libraries.Security.ProposedEndpointName is null, "Libraries are not endpoints");
Check(Registry.Filter(kind: ComponentKind.Application, platform: ComponentPlatform.Android).Single() == first, "Platform filter");
Check(Registry.Filter(category: ComponentCategory.Music, status: ComponentStatus.Existing).Single() == first, "Category filter");
Check(first.Platforms.Single(p => p.Platform == ComponentPlatform.Android).ApplicationId == "com.laveyana.lavpulse.mixer", "Actual Android ID");

ComponentId invalid = default;
Check(!invalid.IsValid && invalid.ToString() == "" && invalid == default, "Default ID");
Throws<InvalidOperationException>(() => _ = invalid.Value);
foreach (string? input in new string?[] { null, "", " ", "A.b", "a..b", ".a", "a.", "a_b", "a/b", "a.é", "a\0b", new('a', 129) })
{
    Check(!ComponentId.TryParse(input, out var rejected) && rejected == default, "Reject invalid ID");
    Throws<ArgumentException>(() => _ = new ComponentId(input!));
}
Check(ComponentId.TryParse(new string('a', 128), out _), "Maximum length");
Check(ComponentId.Parse("a-b.0") == new ComponentId("a-b.0"), "Ordinal equality");
Check(ComponentId.Parse("a-b.0").GetHashCode() == new ComponentId("a-b.0").GetHashCode(), "Hash equality");
Check(JsonSerializer.Serialize(first.Id) == "\"com.laveyana.lavpulse\"", "Wire string");
Check(JsonSerializer.Deserialize<ComponentId>(JsonSerializer.Serialize(first.Id)) == first.Id, "Round trip");
foreach (string json in new[] { "null", "123", "{}", "\"A\"", "\"\"" })
    Throws<JsonException>(() => JsonSerializer.Deserialize<ComponentId>(json));
Throws<JsonException>(() => JsonSerializer.Serialize(invalid));
var dict = new Dictionary<ComponentId, int> { [first.Id] = 1 };
Check(JsonSerializer.Deserialize<Dictionary<ComponentId, int>>(JsonSerializer.Serialize(dict))![first.Id] == 1, "JSON dictionary");

var external = new ComponentDescriptor(new("org.example.extension"), "Extension", ComponentKind.Module,
    ComponentStatus.Existing, ComponentCategory.Other);
var catalog = new ComponentCatalog(new[] { external });
Check(catalog.Find(external.Id) == external && Registry.Find(external.Id) is null, "Isolated extension");
Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { first with { Name = "Impostor" } }));
Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { external, external }));
Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { external with { Id = default } }));
Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { external with { Platforms = default } }));
Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { external with { Platforms = ImmutableArray.Create(new PlatformMetadata(ComponentPlatform.Windows), new PlatformMetadata(ComponentPlatform.Windows)) } }));
Throws<NotSupportedException>(() => ((IList<ComponentDescriptor>)entries).Clear());
Throws<NotSupportedException>(() => ((IList<ComponentDescriptor>)catalog.All).Clear());
Check((external with { RepositoryUrl = new Uri("relative", UriKind.Relative) }).ReleasesUrl is null, "Relative URL");
Check((external with { RepositoryUrl = new Uri("https://github.com.evil.example/a/b") }).ReleasesUrl is null, "Wrong host");
Check((external with { RepositoryUrl = new Uri("https://github.com/a/b?x=1") }).ReleasesUrl is null, "Query URL");
Check((external with { RepositoryUrl = new Uri("https://github.com/a/b"), DefaultBranch = "../bad" }).ReadmeUrl is null, "Unsafe branch");
foreach (var url in new[] {
    "https://github.com/a/b/.", "https://github.com/a/b/c/..", "https://github.com/a//b",
    "https://github.com//a/b", "https://github.com/a/b//", "https://github.com/a/%62",
    "https://github.com/a/b?", "https://github.com/a/b#", "https://user@github.com/a/b",
    "https://github.com:444/a/b", "http://github.com/a/b" })
{
    var descriptor = external with { RepositoryUrl = new Uri(url), DefaultBranch = "master" };
    Check(descriptor.RepositorySlug is null && descriptor.ReleasesUrl is null && descriptor.ReadmeUrl is null, "Reject ambiguous repo: " + url);
}
var canonicalRepo = external with { RepositoryUrl = new Uri("https://github.com/a/b/"), DefaultBranch = "master" };
Check(canonicalRepo.RepositorySlug == "a/b" && canonicalRepo.ReleasesUrl?.AbsoluteUri == "https://github.com/a/b/releases", "Canonical trailing slash");
var legacy = external with { WindowsExecutable = "Example.exe" };
var legacyCatalog = new ComponentCatalog(new[] { legacy });
Check(legacy.GetPlatform(ComponentPlatform.Windows)?.Executable == "Example.exe", "Legacy platform metadata");
Check(legacyCatalog.Filter(platform: ComponentPlatform.Windows).Contains(legacy), "Legacy platform filter");
var mixed = legacy with { Platforms = ImmutableArray.Create(new PlatformMetadata(ComponentPlatform.Windows, Architecture: "x64")) };
Check(mixed.GetPlatform(ComponentPlatform.Windows) is { Executable: "Example.exe", Architecture: "x64" }, "Merge legacy executable with declared platform");
Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { mixed with { WindowsExecutable = "Other.exe", Platforms = ImmutableArray.Create(new PlatformMetadata(ComponentPlatform.Windows, "Example.exe")) } }));
Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { external with { Kind = ComponentKind.Library, ProposedEndpointName = "example" } }));
Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { external with { WindowsExecutable = " " } }));
Check(external.GetPlatform(ComponentPlatform.Unknown) is null && external.GetPlatform((ComponentPlatform)999) is null, "Unknown platform");
var source = new List<ComponentDescriptor> { external };
var snapshot = new ComponentCatalog(source);
source.Clear();
Check(snapshot.Find(external.Id) == external, "Source collection mutation does not affect snapshot");
var renamed = first with { Name = "Renamed" };
Check(renamed.Id == first.Id, "Display name independent of identity");
foreach (var executable in new[] { "../bad.exe", "..\\bad.exe", "C:\\bad.exe", "/bad.exe",
    "a.exe:stream", "a?.exe", "a.exe ", "CON.exe", "NUL.any.exe", "COM1.exe", "LPT².exe", ".exe", "a.dll" })
{
    Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { external with { WindowsExecutable = executable } }));
    Throws<ArgumentException>(() => _ = new ComponentCatalog(new[] { external with {
        Platforms = ImmutableArray.Create(new PlatformMetadata(ComponentPlatform.Windows, executable)) } }));
}
foreach (var executable in new[] { "My App.EXE", "example.v2.exe", "Laveyana.LavPulse.exe" })
{
    var app = external with { WindowsExecutable = executable };
    Check(new ComponentCatalog(new[] { app }).Find(app.Id)?.GetPlatform(ComponentPlatform.Windows)?.Executable == executable,
        "Valid Windows executable name");
}
Parallel.For(0, 1000, _ => Check(Registry.Find(first.Id) == first && catalog.Find(external.Id) == external, "Concurrent lookup"));
Console.WriteLine("Registry checks passed.");

static void Check(bool value, string name) { if (!value) throw new Exception(name); }
static void Throws<T>(Action action) where T : Exception
{
    try { action(); }
    catch (T) { return; }
    throw new Exception($"Expected {typeof(T).Name}");
}
