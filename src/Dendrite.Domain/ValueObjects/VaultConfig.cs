using Dendrite.Domain.Abstractions;

namespace Dendrite.Domain.ValueObjects;

public sealed class VaultConfig : ValueObject
{
    private static readonly string[] DefaultIgnores = ["index.md", "index", ".templates", ".dendrite"];

    public string VaultName { get; }
    public string VaultPath { get; }
    public string TemplatesDir { get; }
    public IReadOnlyList<string> ExcludeIndexFiles { get; }
    public bool OverrideDefaultIgnores { get; }
    public DailyNotes DailyNotes { get; }

    public VaultConfig(
        string vaultName,
        string vaultPath,
        string templatesDir,
        IReadOnlyList<string> excludeIndexFiles,
        bool overrideDefaultIgnores,
        DailyNotes dailyNotes)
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

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return VaultName;
        yield return VaultPath;
        yield return TemplatesDir;
        yield return OverrideDefaultIgnores;
        yield return DailyNotes;
        yield return ExcludeIndexFiles.Count;
        foreach (var exclude in ExcludeIndexFiles)
            yield return exclude;
    }
}
