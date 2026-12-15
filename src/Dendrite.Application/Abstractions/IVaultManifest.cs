using Dendrite.Domain.Models;

namespace Dendrite.Application.Abstractions;

public interface IVaultManifest
{
    VaultConfig? Read(string vaultPath);

    void Write(VaultConfig config);
}
