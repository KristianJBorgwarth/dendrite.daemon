using Dendrite.Domain.Enums;

namespace Dendrite.Domain.Models;

public sealed class ParsedLink
{
    public LinkKind Kind { get; }
    public string Target { get; }

    public ParsedLink(LinkKind kind, string target)
    {
        Kind = kind;
        Target = target;
    }
}
