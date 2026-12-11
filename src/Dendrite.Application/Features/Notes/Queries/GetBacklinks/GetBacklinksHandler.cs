using Dendrite.Application.Abstractions;
using Dendrite.Application.Dtos;
using Mediator;

namespace Dendrite.Application.Features.Notes.Queries.GetBacklinks;

public sealed class GetBacklinksHandler(INoteQueries queries) : IQueryHandler<GetBacklinks, List<BacklinkDto>>
{
    public ValueTask<List<BacklinkDto>> Handle(GetBacklinks q, CancellationToken ct) =>
        ValueTask.FromResult(queries.GetBacklinks(q.Path));
}
