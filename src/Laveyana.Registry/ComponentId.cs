using System.Text.Json;
using System.Text.Json.Serialization;

namespace Laveyana.Registry;

/// <summary>Stable logical component identifier; not a credential.</summary>
[JsonConverter(typeof(ComponentIdJsonConverter))]
public readonly record struct ComponentId
{
    private readonly string? value;
    public const int MaximumLength = 128;
    public bool IsValid => value is not null;
    public string Value => value ?? throw new InvalidOperationException("Uninitialized component identifier.");

    public ComponentId(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (!IsCanonical(value))
            throw new ArgumentException("Use lowercase ASCII letters, digits, hyphens and nonempty dot-separated segments (1–128 characters).", nameof(value));
        this.value = value;
    }

    // Only callers that already validated the canonical grammar may use this constructor.
    private ComponentId(string value, bool validated) => this.value = value;

    public static bool TryParse(string? value, out ComponentId id)
    {
        if (value is not null && IsCanonical(value))
        {
            id = new ComponentId(value, validated: true);
            return true;
        }
        id = default;
        return false;
    }

    public static ComponentId Parse(string value) => new(value);

    private static bool IsCanonical(string value)
    {
        if (value.Length is 0 or > MaximumLength) return false;
        bool segmentHasCharacter = false;
        foreach (char c in value)
        {
            if (c == '.')
            {
                if (!segmentHasCharacter) return false;
                segmentHasCharacter = false;
            }
            else if (c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-')
                segmentHasCharacter = true;
            else return false;
        }
        return segmentHasCharacter;
    }

    public bool Equals(ComponentId other) => string.Equals(value, other.value, StringComparison.Ordinal);
    public override int GetHashCode() => value is null ? 0 : StringComparer.Ordinal.GetHashCode(value);
    public override string ToString() => value ?? string.Empty;
}

/// <summary>Canonical JSON string representation; rejects invalid and uninitialized IDs.</summary>
public sealed class ComponentIdJsonConverter : JsonConverter<ComponentId>
{
    public override ComponentId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String || !ComponentId.TryParse(reader.GetString(), out var id))
            throw new JsonException("Invalid component identifier.");
        return id;
    }

    public override void Write(Utf8JsonWriter writer, ComponentId value, JsonSerializerOptions options)
    {
        if (!value.IsValid) throw new JsonException("Uninitialized component identifier.");
        writer.WriteStringValue(value.Value);
    }

    public override ComponentId ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        ComponentId.TryParse(reader.GetString(), out var id) ? id : throw new JsonException("Invalid component identifier key.");

    public override void WriteAsPropertyName(Utf8JsonWriter writer, ComponentId value, JsonSerializerOptions options)
    {
        if (!value.IsValid) throw new JsonException("Uninitialized component identifier.");
        writer.WritePropertyName(value.Value);
    }
}
