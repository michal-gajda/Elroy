namespace Elroy.Contracts;

public sealed record class NameChanged
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
}
