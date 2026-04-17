namespace Elroy.ViewModels;

public interface IUserDialogService
{
    bool Confirm(string title, string message);
}
