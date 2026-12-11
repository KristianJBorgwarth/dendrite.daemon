using Dendrite.Application.Abstractions;
using Dendrite.Application.Dtos;
using Mediator;

namespace Dendrite.Application.Features.Notes.Queries.GetNotesByCf;

public sealed class GetNotesByCfHandler(INoteQueries queries) : IQueryHandler<GetNotesByCf, List<NoteDto>>
{
    public ValueTask<List<NoteDto>> Handle(GetNotesByCf q, CancellationToken ct) =>
        ValueTask.FromResult(queries.GetNotesByCustomFrontMatter(q.Key, q.Value));
}
