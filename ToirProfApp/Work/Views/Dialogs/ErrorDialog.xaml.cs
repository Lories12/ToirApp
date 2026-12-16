using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class ErrorDialog : Window
{
    public ErrorDialog(ErrorDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
