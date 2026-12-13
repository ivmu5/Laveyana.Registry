namespace Laveyana.Registry;

/// <summary>Stable logical component identifier; not a credential.</summary>
public readonly record struct ComponentId
{
    private readonly string? value;
    public string Value => value ?? throw new InvalidOperationException("Uninitialized component identifier.");

    public ComponentId(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        if (value.Length > 128 || value.Split('.').Any(part => part.Length == 0 ||
            !part.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-')))
            throw new ArgumentException("Use lowercase ASCII letters, digits, hyphens and dot-separated segments.", nameof(value));
        this.value = value;
    }

    public override string ToString() => Value;
}
