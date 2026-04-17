namespace Elroy.Application.Names.Queries;

using Elroy.Application.Names.QueryResults;

public sealed record class GetName : IRequest<NameResult>
{
    public required NameId Id { get; init; }
}
