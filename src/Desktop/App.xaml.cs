namespace Elroy.Desktop;

using Elroy.Application;
using Elroy.Infrastructure;
using Elroy.ViewModels;
using Elroy.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public partial class App : System.Windows.Application
{
    public App()
    {
        var services = new ServiceCollection();

        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false)
            .AddUserSecrets<App>()
            .AddEnvironmentVariables()
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging();

        services.AddDesktop();
        services.AddViews();
        services.AddViewModels();
        services.AddInfrastructure(configuration);
        services.AddApplication();

        var provider = services.BuildServiceProvider();

        Ioc.Default.ConfigureServices(provider);
    }

    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);

        var mainView = Ioc.Default.GetRequiredService<MainView>();
        MainWindow = mainView;
        mainView.Show();
    }
}
