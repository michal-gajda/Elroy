namespace Elroy.Infrastructure.Mvvm.EventHandlers;

using CommunityToolkit.Mvvm.Messaging;
using Contract = Elroy.Contracts.NameChanged;
using Event = Elroy.Application.Names.Events.NameChanged;

internal sealed class NameChangedHandler(IMessenger messenger) : INotificationHandler<Event>
{
    public Task Handle(Event notification, CancellationToken cancellationToken)
    {
        var contract = new Contract
        {
            Id = notification.Id.Value,
            Name = notification.Name,
        };

        messenger.Send(new Messages.NameChangedMessage(contract));
        return Task.CompletedTask;
    }
}
