using Work.Infrastructure;
using Work.Services;

namespace Work.ViewModels;

public sealed class LoginWindowViewModel : ObservableObject
{
    private readonly IAuthService _auth;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _error = string.Empty;
    private bool _isBusy;

    public event EventHandler? LoginSucceeded;

    public LoginWindowViewModel(IAuthService auth)
    {
        _auth = auth;
        LoginCommand = new RelayCommand(async () => await LoginAsync(), () => !IsBusy);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string Error
    {
        get => _error;
        set => SetProperty(ref _error, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            SetProperty(ref _isBusy, value);
            LoginCommand.RaiseCanExecuteChanged();
        }
    }

    public RelayCommand LoginCommand { get; }

    private async Task LoginAsync()
    {
        Error = string.Empty;
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            Error = "Введите электронную почту и пароль.";
            return;
        }

        IsBusy = true;
        try
        {
            var success = await _auth.AuthenticateAsync(Email, Password);
            if (!success)
            {
                Error = "Неверная электронная почта или пароль.";
                return;
            }
            LoginSucceeded?.Invoke(this, EventArgs.Empty);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
