using Dendrite.Application.Abstractions;
using Dendrite.Application.Dtos;
using Mediator;

namespace Dendrite.Application.Features.Diagnostics.Queries.LinkDiagnostics;

public sealed class LinkDiagnosticsHandler(INoteQueries queries)
    : IQueryHandler<LinkDiagnostics, List<LinkDiagnosticDto>>
{
    public ValueTask<List<LinkDiagnosticDto>> Handle(LinkDiagnostics q, CancellationToken ct) =>
        ValueTask.FromResult(queries.GetLinkDiagnostics(q.Path));
}
