namespace Elroy.Desktop;

using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static void AddDesktop(this IServiceCollection services)
    {
        services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
    }
}
