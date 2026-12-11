using Dendrite.Application.Abstractions;
using Dendrite.Application.Vaults;
using Mediator;

namespace Dendrite.Application.Features.Vault.Commands.UseVault;

public sealed class UseVaultHandler(VaultRegistry registry, IVaultCatalog catalog) : ICommandHandler<UseVault, Unit>
{
    public ValueTask<Unit> Handle(UseVault cmd, CancellationToken ct)
    {
        registry.Use(cmd.Vault);
        catalog.Save(registry.ToState());
        return ValueTask.FromResult(Unit.Value);
    }
}
