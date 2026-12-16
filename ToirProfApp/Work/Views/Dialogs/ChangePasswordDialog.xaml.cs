using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class ChangePasswordDialog : Window
{
    public ChangePasswordDialog(ChangePasswordDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        CurrentPasswordBox.PasswordChanged += (_, _) => viewModel.CurrentPassword = CurrentPasswordBox.Password;
        NewPasswordBox.PasswordChanged += (_, _) => viewModel.NewPassword = NewPasswordBox.Password;
        ConfirmPasswordBox.PasswordChanged += (_, _) => viewModel.ConfirmPassword = ConfirmPasswordBox.Password;
    }
}
