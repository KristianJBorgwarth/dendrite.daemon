using System.Text.Json;
using System.Text.Json.Serialization;
using Dendrite.Application.Dtos;
using Dendrite.Application.Features.Completion.Queries.CompleteSlug;
using Dendrite.Application.Features.Completion.Queries.CompleteTag;
using Dendrite.Application.Features.Diagnostics.Queries.LinkDiagnostics;
using Dendrite.Application.Features.Notes.Commands.CreateNote;
using Dendrite.Application.Features.Notes.Commands.DeleteNote;
using Dendrite.Application.Features.Notes.Commands.SaveNote;
using Dendrite.Application.Features.Notes.Queries.GetBacklinks;
using Dendrite.Application.Features.Notes.Queries.GetNotesByCf;
using Dendrite.Application.Features.Notes.Queries.GetNotesByTag;
using Dendrite.Application.Features.Notes.Queries.GotoNote;
using Dendrite.Application.Features.Vault.Commands.CreateVault;
using Dendrite.Application.Features.Vault.Commands.InitializeVault;
using Dendrite.Application.Features.Vault.Commands.OpenVault;
using Dendrite.Application.Features.Vault.Commands.RebuildIndex;
using Dendrite.Application.Features.Vault.Commands.RemoveVault;
using Dendrite.Application.Features.Vault.Commands.UseVault;
using Dendrite.Application.Features.Vault.Queries.ListVaults;

namespace Dendrite.Daemon.Rpc;

public sealed class RpcRequest
{
    [JsonPropertyName("jsonrpc")] public string? JsonRpc { get; init; }
    [JsonPropertyName("id")] public JsonElement? Id { get; init; }
    [JsonPropertyName("method")] public string? Method { get; init; }
    [JsonPropertyName("params")] public JsonElement? Params { get; init; }
}

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(RpcRequest))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(InitializeVault))]
[JsonSerializable(typeof(RebuildIndex))]
[JsonSerializable(typeof(ListVaults))]
[JsonSerializable(typeof(CreateVault))]
[JsonSerializable(typeof(RemoveVault))]
[JsonSerializable(typeof(UseVault))]
[JsonSerializable(typeof(OpenVault))]
[JsonSerializable(typeof(List<VaultInfoDto>))]
[JsonSerializable(typeof(CreateNote))]
[JsonSerializable(typeof(SaveNote))]
[JsonSerializable(typeof(DeleteNote))]
[JsonSerializable(typeof(GotoNote))]
[JsonSerializable(typeof(GetBacklinks))]
[JsonSerializable(typeof(GetNotesByTag))]
[JsonSerializable(typeof(GetNotesByCf))]
[JsonSerializable(typeof(CompleteTag))]
[JsonSerializable(typeof(CompleteSlug))]
[JsonSerializable(typeof(LinkDiagnostics))]
[JsonSerializable(typeof(GotoNoteResult))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(List<NoteDto>))]
[JsonSerializable(typeof(List<BacklinkDto>))]
[JsonSerializable(typeof(List<LinkDiagnosticDto>))]
internal sealed partial class RpcJsonContext : JsonSerializerContext;
