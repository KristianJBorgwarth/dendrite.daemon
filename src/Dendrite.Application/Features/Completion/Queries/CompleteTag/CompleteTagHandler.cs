using Dendrite.Application.Abstractions;
using Mediator;

namespace Dendrite.Application.Features.Completion.Queries.CompleteTag;

public sealed class CompleteTagHandler(INoteQueries queries) : IQueryHandler<CompleteTag, List<string>>
{
    public ValueTask<List<string>> Handle(CompleteTag q, CancellationToken ct)
    {
        var names = queries.SearchTags(q.Query);
        Log.Debug($"Got tags for '{q.Query}': {names.Count}");
        return ValueTask.FromResult(names);
    }
}
