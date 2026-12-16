using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class AssignTeamDialog : Window
{
    public AssignTeamDialog(AssignTeamDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
