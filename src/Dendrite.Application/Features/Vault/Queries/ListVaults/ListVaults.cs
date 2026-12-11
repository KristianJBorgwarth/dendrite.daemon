using Dendrite.Application.Dtos;
using Mediator;

namespace Dendrite.Application.Features.Vault.Queries.ListVaults;

public sealed record ListVaults : IQuery<List<VaultInfoDto>>;
