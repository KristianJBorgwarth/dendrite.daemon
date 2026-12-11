using Dendrite.Domain.Abstractions;

namespace Dendrite.Domain.ValueObjects;

public sealed class CustomFrontMatter : ValueObject
{
    public string Key { get; }
    public string Value { get; }

    public CustomFrontMatter(string key, string value)
    {
        Key = key;
        Value = value;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Key;
        yield return Value;
    }
}
