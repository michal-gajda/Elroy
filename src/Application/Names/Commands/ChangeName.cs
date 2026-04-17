namespace Elroy.Application.Names.Commands;

public sealed record class ChangeName : IRequest
{
    public required NameId Id { get; init; }
    public required string Name { get; init; }
}
