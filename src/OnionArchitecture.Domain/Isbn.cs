namespace OnionArchitecture.Domain;

public sealed record Isbn
{
    public string Value { get; }

    public Isbn(string value)
    {
        var normalized = (value ?? string.Empty).Replace("-", "").Trim();
        if (normalized.Length is not (10 or 13))
            throw new ArgumentException("ISBN must have 10 or 13 digits.", nameof(value));

        Value = normalized;
    }

    public override string ToString() => Value;
}
