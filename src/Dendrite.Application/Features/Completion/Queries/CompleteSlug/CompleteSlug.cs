using Dendrite.Application.Vaults;
using Mediator;

namespace Dendrite.Application.Features.Completion.Queries.CompleteSlug;

public sealed record CompleteSlug : IQuery<List<string>>, IVaultRequest
{
    public string Query { get; }
    public string? Vault { get; }

    public CompleteSlug(string query, string? vault = null)
    {
        Query = query;
        Vault = vault;
    }
}
