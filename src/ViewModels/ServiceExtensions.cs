namespace Elroy.ViewModels;

using Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static void AddViewModels(this IServiceCollection services)
    {
        services.AddSingleton<MainViewModel>();
    }
}
