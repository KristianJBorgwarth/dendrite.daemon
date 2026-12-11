using Dendrite.Application.Abstractions;
using Dendrite.Application.Dtos;
using Mediator;

namespace Dendrite.Application.Features.Notes.Queries.GetNotesByTag;

public sealed class GetNotesByTagHandler(INoteQueries queries) : IQueryHandler<GetNotesByTag, List<NoteDto>>
{
    public ValueTask<List<NoteDto>> Handle(GetNotesByTag q, CancellationToken ct) =>
        ValueTask.FromResult(queries.GetNotesByTag(q.Tag));
}
