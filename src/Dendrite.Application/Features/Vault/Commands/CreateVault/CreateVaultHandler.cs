using Dendrite.Application.Abstractions;
using Dendrite.Application.Services;
using Dendrite.Application.Vaults;
using Mediator;

namespace Dendrite.Application.Features.Vault.Commands.CreateVault;

public sealed class CreateVaultHandler(
    VaultInitializer initializer,
    IVaultScaffolder scaffolder,
    VaultRegistry registry,
    IVaultManifest manifest) : ICommandHandler<CreateVault, Unit>
{
    public ValueTask<Unit> Handle(CreateVault cmd, CancellationToken ct)
    {
        var config = VaultInitializer.ToConfig(cmd.Config.WithDefaults());
        VaultRegistry.ValidateName(config.VaultName);

        var alreadyRegistered = registry.CheckAvailability(config);
        if (!alreadyRegistered && !scaffolder.IsEmptyOrMissing(config.VaultPath) && !scaffolder.LooksLikeVault(config))
            throw new InvalidOperationException(
                $"'{config.VaultPath}' is not empty and is not a vault — refusing to create one there");

        scaffolder.Scaffold(config);
        manifest.Write(config);
        initializer.Initialize(config, activate: true);
        return ValueTask.FromResult(Unit.Value);
    }
}
