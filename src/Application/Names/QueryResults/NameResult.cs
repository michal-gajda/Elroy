namespace Elroy.Application.Names.QueryResults;

public sealed record class NameResult
{
    public required NameId Id { get; init; }
    public required string Name { get; init; }
}
