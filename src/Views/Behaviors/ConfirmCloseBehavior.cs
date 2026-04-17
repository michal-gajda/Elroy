namespace Elroy.Views.Behaviors;

using System.ComponentModel;
using Elroy.ViewModels;
using Microsoft.Xaml.Behaviors;

public sealed class ConfirmCloseBehavior : Behavior<System.Windows.Window>
{
    private IRequestClose? requestClose;

    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.Closing += OnClosing;
        AssociatedObject.DataContextChanged += OnDataContextChanged;
        AttachRequestCloseHandler(AssociatedObject.DataContext);
    }

    protected override void OnDetaching()
    {
        DetachRequestCloseHandler();
        AssociatedObject.DataContextChanged -= OnDataContextChanged;
        AssociatedObject.Closing -= OnClosing;
        base.OnDetaching();
    }

    private void OnDataContextChanged(object sender, System.Windows.DependencyPropertyChangedEventArgs e)
    {
        DetachRequestCloseHandler();
        AttachRequestCloseHandler(e.NewValue);
    }

    private void AttachRequestCloseHandler(object? dataContext)
    {
        requestClose = dataContext as IRequestClose;

        if (requestClose is not null)
        {
            requestClose.RequestClose += OnRequestClose;
        }
    }

    private void DetachRequestCloseHandler()
    {
        if (requestClose is not null)
        {
            requestClose.RequestClose -= OnRequestClose;
            requestClose = null;
        }
    }

    private void OnRequestClose(object? sender, EventArgs e)
    {
        AssociatedObject.Close();
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (AssociatedObject.DataContext is IConfirmClose confirmClose)
        {
            e.Cancel = !confirmClose.CanClose();
        }
    }
}
