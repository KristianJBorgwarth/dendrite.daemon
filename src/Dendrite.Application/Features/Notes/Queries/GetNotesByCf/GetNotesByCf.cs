using Dendrite.Application.Vaults;
using Dendrite.Application.Dtos;
using Mediator;

namespace Dendrite.Application.Features.Notes.Queries.GetNotesByCf;

public sealed record GetNotesByCf : IQuery<List<NoteDto>>, IVaultRequest
{
    public string Key { get; }
    public string Value { get; }
    public string? Vault { get; }

    public GetNotesByCf(string key, string value, string? vault = null)
    {
        Key = key;
        Value = value;
        Vault = vault;
    }
}
