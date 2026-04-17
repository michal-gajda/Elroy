namespace Elroy.Desktop;

using CommunityToolkit.Mvvm.Messaging;
using Elroy.Desktop.Services;
using Elroy.ViewModels;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static void AddDesktop(this IServiceCollection services)
    {
        services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
        services.AddSingleton<IUserDialogService, UserDialogService>();
    }
}
