namespace Elroy.ViewModels;

using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Elroy.Application.Names.Commands;
using Elroy.Application.Names.Queries;
using Elroy.Domain.ValueModels;
using Elroy.Infrastructure.Mvvm.Messages;
using MediatR;

public sealed partial class MainViewModel : ObservableRecipient, IRecipient<NameChangedMessage>, IConfirmClose, IRequestClose
{
    private static readonly NameId MainNameId = new(Guid.Empty);
    private readonly IMediator mediator;
    private readonly IUserDialogService userDialogService;

    public event EventHandler? RequestClose;

    public MainViewModel(IMediator mediator, IMessenger messenger, IUserDialogService userDialogService) : base(messenger)
    {
        this.mediator = mediator;
        this.userDialogService = userDialogService;
        IsActive = true;
        Name = "Ładowanie...";
        Status = "Trwa uruchamianie";
    }

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string newName = string.Empty;

    [ObservableProperty]
    private string status = "Gotowe";

    [RelayCommand(AllowConcurrentExecutions = false)]
    private async Task LoadAsync()
    {
        var result = await mediator.Send(new GetName
        {
            Id = MainNameId,
        });

        Name = result.Name;
        NewName = result.Name;
        Status = $"Załadowano nazwę: {result.Name}";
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
        Status = $"Wysłano zmianę nazwy: {name}";
    }

    [RelayCommand]
    private void Exit()
    {
        RequestClose?.Invoke(this, EventArgs.Empty);
    }

    public void Receive(NameChangedMessage message)
    {
        Name = message.Value.Name;
        NewName = message.Value.Name;
        Status = $"Zmieniono nazwę na: {message.Value.Name}";
    }

    public bool CanClose()
    {
        return userDialogService.Confirm("Potwierdzenie", "Czy na pewno chcesz zamknąć okno?");
    }
}
