namespace Elroy.Domain.Entities;

public sealed class NameEntity
{
    public NameId Id { get; private init; }
    public string Name { get; private set; } = string.Empty;

    public NameEntity(NameId id, string name)
    {
        this.Id = id;
        this.ChangeName(name);
    }

    public void ChangeName(string name)
    {
        this.Name = name;
    }
}
