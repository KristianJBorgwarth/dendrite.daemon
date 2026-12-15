using Dendrite.Domain.Aggregates;

namespace Dendrite.Application.Abstractions;

public interface IVaultManifest
{
    VaultConfig? Read(string vaultPath);

    void Write(VaultConfig config);
}
