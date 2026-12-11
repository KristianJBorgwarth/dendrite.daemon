using Dendrite.Application.Abstractions;
using Dendrite.Application.Dtos;
using Dendrite.Application.Vaults;
using Mediator;

namespace Dendrite.Application.Features.Vault.Queries.ListVaults;

public sealed class ListVaultsHandler(
    VaultRegistry registry,
    IIndexDatabase indexes) : IQueryHandler<ListVaults, List<VaultInfoDto>>
{
    public ValueTask<List<VaultInfoDto>> Handle(ListVaults q, CancellationToken ct)
    {
        var vaults = registry.All
            .OrderBy(v => v.VaultName, StringComparer.Ordinal)
            .Select(v => new VaultInfoDto(v.VaultName, v.VaultPath, indexes.CountNotes(v.VaultName), v.VaultName == registry.Active, !Directory.Exists(v.VaultPath)))
            .ToList();

        return ValueTask.FromResult(vaults);
    }
}
