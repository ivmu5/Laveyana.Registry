using System.Text.Json;
using Laveyana.Registry;

// This consumer is copied outside the repository and restored only from the packed artifact.
var pulse = Registry.Applications.LavPulse;
if (pulse.Id.Value != "com.laveyana.lavpulse" ||
    pulse.GetPlatform(ComponentPlatform.Android)?.ApplicationId != "com.laveyana.lavpulse.mixer" ||
    pulse.RepositorySlug != "ivmu5/LavPulse")
    throw new InvalidOperationException("Unexpected application metadata.");

if (!ComponentId.TryParse(pulse.Id.Value, out var id) ||
    !Registry.TryFind(id, out var descriptor) || descriptor.Name != "LavPulse")
    throw new InvalidOperationException("Public lookup API failed.");

var json = JsonSerializer.Serialize(id);
if (json != "\"com.laveyana.lavpulse\"" || JsonSerializer.Deserialize<ComponentId>(json) != id)
    throw new InvalidOperationException("Component ID wire contract changed.");

var custom = new ComponentDescriptor(new ComponentId("org.example.plugin"), "Example",
    ComponentKind.Module, ComponentStatus.Existing, ComponentCategory.Other);
var catalog = new ComponentCatalog(new[] { custom });
if (catalog.Find(custom.Id) != custom || Registry.Find(custom.Id) is not null ||
    Registry.Filter(kind: ComponentKind.Application, platform: ComponentPlatform.Windows).Count != 3)
    throw new InvalidOperationException("Catalog isolation or platform filter failed.");

Console.WriteLine("Packed Registry consumer passed.");
