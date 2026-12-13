using System.Collections.Immutable;
using System.Text.Json;
using Laveyana.Registry;

var first = Registry.Applications.LavPulse;
var entries = Registry.All;
Check(first is not null && entries.All(entry => entry is not null), "Nested-first initialization");
Check(entries.Select(entry => entry.Id).Distinct().Count() == entries.Count, "Unique component IDs");
Check(entries.Select(x => x.Id.Value).SequenceEqual(entries.Select(x => x.Id.Value).Order(StringComparer.Ordinal)), "Stable ordering");
Check(Registry.Find(first!.Id) == first, "Typed lookup");
Check(Registry.TryFind(first.Id, out var found) && found == first, "TryFind");
Check(Registry.Find(default) is null && Registry.Find(new("unknown.component")) is null, "Unknown lookup");
Check(first.ReleasesUrl?.AbsoluteUri == "https://github.com/ivmu5/LavPulse/releases", "Release URL");
Check(first.ReadmeUrl?.AbsoluteUri == "https://github.com/ivmu5/LavPulse/blob/master/README.md", "README URL");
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
Parallel.For(0, 1000, _ => Check(Registry.Find(first.Id) == first && catalog.Find(external.Id) == external, "Concurrent lookup"));
Console.WriteLine("Registry checks passed.");

static void Check(bool value, string name) { if (!value) throw new Exception(name); }
static void Throws<T>(Action action) where T : Exception
{
    try { action(); }
    catch (T) { return; }
    throw new Exception($"Expected {typeof(T).Name}");
}
