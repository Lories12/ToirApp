using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class CloseWorkOrderDialog : Window
{
    public CloseWorkOrderDialog(CloseWorkOrderDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
