using Mediator;

namespace Dendrite.Application.Features.Vault.Commands.UseVault;

public sealed record UseVault : ICommand<Unit>
{
    public string Vault { get; }

    public UseVault(string vault)
    {
        Vault = vault;
    }
}
