namespace Elroy.Views;

using Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{
    public static void AddViews(this IServiceCollection services)
    {
        services.AddSingleton<MainView>();
    }
}
