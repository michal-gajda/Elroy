namespace Elroy.Views;

using Elroy.ViewModels;

public partial class MainView : System.Windows.Window
{
    public MainView(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
