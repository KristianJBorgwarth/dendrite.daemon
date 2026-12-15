using Dendrite.Domain.ValueObjects;

namespace Dendrite.Domain.Aggregates;

#pragma warning disable IDE0290 // Use primary constructor
public sealed class VaultConfig
{
    private static readonly string[] DefaultIgnores = ["index.md", "index", ".templates", ".dendrite"];

    public string VaultName { get; }
    public string VaultPath { get; }
    public string TemplatesDir { get; }
    public IReadOnlyList<string> ExcludeIndexFiles { get; }
    public bool OverrideDefaultIgnores { get; }
    public DailyNoteSettings DailyNotes { get; }

    public VaultConfig(
        string vaultName,
        string vaultPath,
        string templatesDir,
        IReadOnlyList<string> excludeIndexFiles,
        bool overrideDefaultIgnores,
        DailyNoteSettings dailyNotes)
    {
        VaultName = vaultName;
        VaultPath = vaultPath;
        TemplatesDir = templatesDir;
        ExcludeIndexFiles = excludeIndexFiles;
        OverrideDefaultIgnores = overrideDefaultIgnores;
        DailyNotes = dailyNotes;
    }

    public IReadOnlyList<string> EffectiveExcludes =>
        OverrideDefaultIgnores ? ExcludeIndexFiles : [.. DefaultIgnores, .. ExcludeIndexFiles];

    public VaultConfig WithPath(string vaultPath) =>
        new(VaultName, vaultPath, TemplatesDir, ExcludeIndexFiles, OverrideDefaultIgnores, DailyNotes);
}
