using Mediator;

namespace Dendrite.Application.Features.Vault.Commands.CreateVault;

public sealed record CreateVault : ICommand<Unit>
{
    public VaultConfigDto Config { get; }

    public CreateVault(VaultConfigDto config)
    {
        Config = config;
    }
}
