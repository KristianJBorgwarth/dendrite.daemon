namespace Dendrite.Domain.Services;

public sealed class FrontMatter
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
}
