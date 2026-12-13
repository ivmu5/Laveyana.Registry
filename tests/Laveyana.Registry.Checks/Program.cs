using Laveyana.Registry;

var first = Registry.Applications.LavPulse;
var entries = Registry.All;
Check(first is not null && entries.All(entry => entry is not null), "Nested-first initialization");
Check(entries.Select(entry => entry.Id).Distinct().Count() == entries.Count, "Unique component IDs");
Check(Registry.Find(Registry.Applications.LavPulse.Id) == Registry.Applications.LavPulse, "Typed lookup");
Check(Registry.Applications.LavPulse.ReleasesUrl?.AbsoluteUri == "https://github.com/ivmu5/LavPulse/releases", "Release URL");
Check(Registry.Services.LavHubAgent.Status == ComponentStatus.Planned, "Agent marked planned");
try { _ = new ComponentId("Invalid ID"); throw new Exception("Invalid ID accepted"); }
catch (ArgumentException) { }
Console.WriteLine("Registry checks passed.");
static void Check(bool value, string name) { if (!value) throw new Exception(name); }
