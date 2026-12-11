using Dendrite.Application.Abstractions;
using Mediator;

namespace Dendrite.Application.Features.Completion.Queries.CompleteSlug;

public sealed class CompleteSlugHandler(INoteQueries queries) : IQueryHandler<CompleteSlug, List<string>>
{
    public ValueTask<List<string>> Handle(CompleteSlug q, CancellationToken ct) =>
        ValueTask.FromResult(queries.SearchNotes(q.Query).Select(n => n.Slug).ToList());
}
