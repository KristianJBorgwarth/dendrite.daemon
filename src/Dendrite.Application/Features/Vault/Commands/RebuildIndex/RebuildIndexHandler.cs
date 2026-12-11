using Dendrite.Application.Services;
using Mediator;

namespace Dendrite.Application.Features.Vault.Commands.RebuildIndex;

public sealed class RebuildIndexHandler(IndexRebuilder rebuilder) : ICommandHandler<RebuildIndex, Unit>
{
    public ValueTask<Unit> Handle(RebuildIndex cmd, CancellationToken ct)
    {
        rebuilder.Rebuild();
        return ValueTask.FromResult(Unit.Value);
    }
}
