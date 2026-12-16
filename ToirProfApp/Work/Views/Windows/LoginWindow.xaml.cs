using System.Windows;
using Work.ViewModels;

namespace Work.Views.Windows;

public partial class LoginWindow : Window
{
    public LoginWindow(LoginWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        var passwordBox = FindName("LoginPasswordBox") as System.Windows.Controls.PasswordBox;
        if (passwordBox is not null)
            passwordBox.PasswordChanged += (_, _) => viewModel.Password = passwordBox.Password;

        var loginButton = FindName("LoginButton") as System.Windows.Controls.Button;
        if (loginButton is not null)
            loginButton.Command = viewModel.LoginCommand;

        viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(viewModel.Error))
            {
                var errorText = FindName("LoginErrorText") as System.Windows.Controls.TextBlock;
                if (errorText is not null)
                    errorText.Text = viewModel.Error;
            }
        };
    }
}
