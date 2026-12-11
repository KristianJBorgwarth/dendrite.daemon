using Dendrite.Application.Abstractions;
using Dendrite.Application.Vaults;
using Mediator;

namespace Dendrite.Application.Features.Vault.Commands.RemoveVault;

public sealed class RemoveVaultHandler(
    VaultRegistry registry,
    IIndexDatabase indexes,
    IVaultCatalog catalog) : ICommandHandler<RemoveVault, Unit>
{
    public ValueTask<Unit> Handle(RemoveVault cmd, CancellationToken ct)
    {
        if (!registry.Remove(cmd.Vault))
            throw new InvalidOperationException($"unknown vault '{cmd.Vault}'");

        indexes.Close(cmd.Vault);
        catalog.Save(registry.ToState());
        return ValueTask.FromResult(Unit.Value);
    }
}
