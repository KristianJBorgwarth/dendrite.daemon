using Dendrite.Application.Abstractions;
using Dendrite.Domain.Models;
using Mediator;

namespace Dendrite.Application.Features.Notes.Commands.DeleteNote;

public sealed class DeleteNoteHandler(IUnitOfWork uow, INoteRepository notes) : ICommandHandler<DeleteNote, Unit>
{
    public ValueTask<Unit> Handle(DeleteNote cmd, CancellationToken ct)
    {
        using var tx = uow.Begin();

        var note = notes.GetByPath(cmd.Path)
                   ?? throw new InvalidOperationException($"note not found: {cmd.Path}");

        notes.Remove(note);

        tx.Commit();
        return ValueTask.FromResult(Unit.Value);
    }
}
