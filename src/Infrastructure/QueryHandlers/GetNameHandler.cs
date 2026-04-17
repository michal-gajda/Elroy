namespace Elroy.Infrastructure.QueryHandlers;

using Elroy.Application.Names.QueryResults;
using Elroy.Application.Names.Queries;
using Elroy.Domain.Interfaces;

internal sealed class GetNameHandler(INameRepository repository) : IRequestHandler<GetName, NameResult>
{
    public async Task<NameResult> Handle(GetName request, CancellationToken cancellationToken)
    {
        var entity = await repository.LoadAsync(request.Id, cancellationToken);

        if(entity is null)
        {
            return new NameResult
            {
                Id = request.Id,
                Name = "N/A",
            };
        }

        return new NameResult
        {
            Id = entity.Id,
            Name = entity.Name,
        };
    }
}
