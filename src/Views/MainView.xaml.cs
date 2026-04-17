namespace Elroy.Views;

using CommunityToolkit.Mvvm.DependencyInjection;
using Elroy.ViewModels;

public partial class MainView : System.Windows.Window
{
    public MainView()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetRequiredService<MainViewModel>();
    }
}
