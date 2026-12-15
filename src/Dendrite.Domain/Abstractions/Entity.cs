namespace Dendrite.Domain.Abstractions;

public abstract class Entity(string id)
{
    public string Id { get; } = id;
}
