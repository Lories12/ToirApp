using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class ChangeStatusDialog : Window
{
    public ChangeStatusDialog(ChangeStatusDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
