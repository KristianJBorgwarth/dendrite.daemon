namespace Dendrite.Domain.ValueObjects;

public sealed class DailyNoteSettings
{
    public string Dir { get; }
    public string FilenameFormat { get; }
    public string TemplateName { get; }

    public DailyNoteSettings(string dir, string filenameFormat, string templateName)
    {
        Dir = dir;
        FilenameFormat = filenameFormat;
        TemplateName = templateName;
    }
}
