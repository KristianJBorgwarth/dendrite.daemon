using Dendrite.Application.Abstractions;
using Dendrite.Application.Vaults;
using Dendrite.Domain.FileHandling;
using Dendrite.Domain.Models;
using Mediator;

namespace Dendrite.Application.Features.Notes.Commands.SaveNote;

public sealed class SaveNoteHandler(
    IUnitOfWork uow,
    INoteRepository notes,
    IVaultFiles files,
    VaultContext vault) : ICommandHandler<SaveNote, Unit>
{
    public ValueTask<Unit> Handle(SaveNote cmd, CancellationToken ct)
    {
        var file = NoteFileParser.Parse(vault.Config.VaultPath, cmd.Path, files.ReadText(cmd.Path));

        using var tx = uow.Begin();

        var note = notes.GetBySlug(file.Slug);
        if (note is null)
        {
            notes.Add(Note.Create(file));
        }
        else
        {
            note.Reindex(file);
            notes.Save(note);
        }

        tx.Commit();
        return ValueTask.FromResult(Unit.Value);
    }
}
