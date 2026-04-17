namespace Elroy.Desktop.Services;

using Elroy.ViewModels;

internal sealed class UserDialogService : IUserDialogService
{
    public bool Confirm(string title, string message)
    {
        return System.Windows.MessageBox.Show(
            message,
            title,
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question,
            System.Windows.MessageBoxResult.No) == System.Windows.MessageBoxResult.Yes;
    }
}
