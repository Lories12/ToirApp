using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class WorkOrderCreateDialog : Window
{
    public WorkOrderCreateDialog(WorkOrderCreateDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
