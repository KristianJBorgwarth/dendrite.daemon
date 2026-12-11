using Dendrite.Application.Abstractions;
using Dendrite.Application.Services;
using Dendrite.Application.Vaults;
using Dendrite.Domain.FileHandling;
using Dendrite.Domain.Models;
using Mediator;

namespace Dendrite.Application.Features.Notes.Commands.CreateNote;

public sealed class CreateNoteHandler(
    IUnitOfWork uow,
    INoteRepository notes,
    TemplateRenderer templates,
    VaultContext vault) : ICommandHandler<CreateNote, string>
{
    public ValueTask<string> Handle(CreateNote cmd, CancellationToken ct)
    {
        var template = templates.Render(cmd.TemplateName, cmd.Title, cmd.Directory);
        var notePath = Path.GetFullPath(Path.Join(vault.Config.VaultPath, cmd.Directory, template.Filename));

        using var tx = uow.Begin();

        if (notes.GetBySlug(template.Slug) is not null)
            return ValueTask.FromResult(notePath);

        notes.Add(Note.Create(new NoteFile(notePath, cmd.Title, template.Slug, template.FrontMatter, [])));

        tx.Stage(notePath, template.Content);
        tx.Commit();

        return ValueTask.FromResult(notePath);
    }
}
