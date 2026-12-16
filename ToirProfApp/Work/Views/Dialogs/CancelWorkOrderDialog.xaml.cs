using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class CancelWorkOrderDialog : Window
{
    public CancelWorkOrderDialog(CancelWorkOrderDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
