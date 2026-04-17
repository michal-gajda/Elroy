namespace Elroy.Application.Names.Events;

public sealed record class NameChanged : INotification
{
    public required NameId Id { get; init; }
    public required string Name { get; init; }
}
