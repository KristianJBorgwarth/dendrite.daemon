using Dendrite.Domain.Abstractions;

namespace Dendrite.Domain.ValueObjects;

public sealed class DailyNotes : ValueObject
{
    public string Dir { get; }
    public string FilenameFormat { get; }
    public string TemplateName { get; }

    public DailyNotes(string dir, string filenameFormat, string templateName)
    {
        Dir = dir;
        FilenameFormat = filenameFormat;
        TemplateName = templateName;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Dir;
        yield return FilenameFormat;
        yield return TemplateName;
    }
}
