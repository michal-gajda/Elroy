namespace Elroy.ViewModels;

using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Elroy.Application.Names.Commands;
using Elroy.Application.Names.Queries;
using Elroy.Domain.ValueModels;
using Elroy.Infrastructure.Mvvm.Messages;
using MediatR;

public sealed partial class MainViewModel : ObservableRecipient, IRecipient<NameChangedMessage>
{
    private static readonly NameId MainNameId = new(Guid.Empty);
    private readonly IMediator mediator;

    public MainViewModel(IMediator mediator, IMessenger messenger) : base(messenger)
    {
        this.mediator = mediator;
        IsActive = true;
        Name = "Ładowanie...";
    }

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string newName = string.Empty;

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task LoadAsync()
    {
        var result = await mediator.Send(new GetName
        {
            Id = MainNameId,
        });

        Name = result.Name;
        NewName = result.Name;
    }

    [RelayCommand]
    private async Task SetNameAsync()
    {
        var name = string.IsNullOrWhiteSpace(NewName) ? "Elroy" : NewName.Trim();

        await mediator.Send(new ChangeName
        {
            Id = MainNameId,
            Name = name,
        });

        NewName = string.Empty;
    }

    public void Receive(NameChangedMessage message)
    {
        Name = message.Value.Name;
        NewName = message.Value.Name;
    }
}
