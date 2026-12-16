using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class ConfirmDialog : Window
{
    public ConfirmDialog(ConfirmDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
