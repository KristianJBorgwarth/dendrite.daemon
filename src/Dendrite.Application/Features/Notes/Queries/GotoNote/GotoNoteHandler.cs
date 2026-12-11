using Dendrite.Application.Abstractions;
using Dendrite.Application.Dtos;
using Dendrite.Domain.Enums;
using Dendrite.Domain.Services;
using Mediator;

namespace Dendrite.Application.Features.Notes.Queries.GotoNote;

public sealed class GotoNoteHandler(INoteQueries queries) : IQueryHandler<GotoNote, GotoNoteResult?>
{
    public ValueTask<GotoNoteResult?> Handle(GotoNote q, CancellationToken ct)
    {
        var parsed = LinkParser.Parse(q.Link);

        GotoNoteResult? result = parsed.Kind switch
        {
            LinkKind.Note => queries.FindPathBySlug(parsed.Target) is { } path ? new GotoNoteResult(path, "note") : null,
            LinkKind.Url => new GotoNoteResult(parsed.Target, "url"),
            _ => throw new InvalidOperationException("unsupported link type"),
        };

        return ValueTask.FromResult(result);
    }
}
