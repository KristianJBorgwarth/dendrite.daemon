using Dendrite.Domain.ValueObjects;

namespace Dendrite.Application.Vaults;

public sealed class VaultCatalogState
{
    public string? Active { get; init; }

    public List<VaultConfig> Vaults { get; init; } = [];
}
