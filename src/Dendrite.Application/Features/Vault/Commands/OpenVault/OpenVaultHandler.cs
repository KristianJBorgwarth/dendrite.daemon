using Dendrite.Application.Services;
using Mediator;

namespace Dendrite.Application.Features.Vault.Commands.OpenVault;

public sealed class OpenVaultHandler(VaultOpener opener) : ICommandHandler<OpenVault, Unit>
{
    public ValueTask<Unit> Handle(OpenVault cmd, CancellationToken ct)
    {
        opener.Open(cmd.Path, activate: true);
        return ValueTask.FromResult(Unit.Value);
    }
}
