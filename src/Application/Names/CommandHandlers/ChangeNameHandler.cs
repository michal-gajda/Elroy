namespace Elroy.Application.Names.CommandHandlers;

using Elroy.Application.Names.Commands;
using Elroy.Application.Names.Events;
using Elroy.Domain.Interfaces;

internal sealed class ChangeNameHandler(INameRepository repository, IPublisher publisher) : IRequestHandler<ChangeName>
{
    public async Task Handle(ChangeName request, CancellationToken cancellationToken)
    {
        var entity = await repository.LoadAsync(request.Id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.ChangeName(request.Name);
        await repository.SaveAsync(entity, cancellationToken);

        var @event = new NameChanged
        {
            Id = request.Id,
            Name = request.Name,
        };

        await publisher.Publish(@event, cancellationToken);
    }
}
