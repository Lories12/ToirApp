using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class ProfileDialog : Window
{
    public ProfileDialog(ProfileDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
