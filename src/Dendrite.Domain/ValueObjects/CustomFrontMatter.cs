namespace Dendrite.Domain.ValueObjects;

public sealed class CustomFrontMatter
{
    public string Key { get; }
    public string Value { get; }

    public CustomFrontMatter(string key, string value)
    {
        Key = key;
        Value = value;
    }
}
