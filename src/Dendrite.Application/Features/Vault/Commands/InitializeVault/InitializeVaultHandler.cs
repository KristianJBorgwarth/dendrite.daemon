using Dendrite.Application.Services;
using Mediator;

namespace Dendrite.Application.Features.Vault.Commands.InitializeVault;

public sealed class InitializeVaultHandler(VaultInitializer initializer) : ICommandHandler<InitializeVault, Unit>
{
    public ValueTask<Unit> Handle(InitializeVault cmd, CancellationToken ct)
    {
        initializer.Initialize(VaultInitializer.ToConfig(cmd.Config));
        return ValueTask.FromResult(Unit.Value);
    }
}
