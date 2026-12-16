using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class ScheduleEntryDialog : Window
{
    public ScheduleEntryDialog(ScheduleEntryDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
