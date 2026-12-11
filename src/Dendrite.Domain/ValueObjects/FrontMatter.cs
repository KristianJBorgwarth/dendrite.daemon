using Dendrite.Domain.Abstractions;

namespace Dendrite.Domain.ValueObjects;

public sealed class FrontMatter : ValueObject
{
    public static readonly FrontMatter Empty = new("", [], []);

    public string Title { get; }
    public IReadOnlyList<string> Tags { get; }
    public IReadOnlyList<KeyValuePair<string, string>> Custom { get; }

    public FrontMatter(string title, IReadOnlyList<string> tags, IReadOnlyList<KeyValuePair<string, string>> custom)
    {
        Title = title;
        Tags = tags;
        Custom = custom;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Title;
        yield return Tags.Count;
        foreach (var tag in Tags)
            yield return tag;
        yield return Custom.Count;
        foreach (var entry in Custom)
            yield return entry;
    }
}
