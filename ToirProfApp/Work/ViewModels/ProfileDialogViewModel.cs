using Work.Infrastructure;
using Work.Services;

namespace Work.ViewModels;

public sealed class ProfileDialogViewModel : ObservableObject
{
    private string _displayName = "Иванов И.И.";
    private string _email = "ivanov@toirprof.ru";

    public event EventHandler? LogoutRequested;

    public string DisplayName
    {
        get => _displayName;
        set => SetProperty(ref _displayName, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public RelayCommand ChangePasswordCommand { get; }
    public RelayCommand LogoutCommand { get; }

    public ProfileDialogViewModel(IDialogService dialogs)
    {
        ChangePasswordCommand = new RelayCommand(() => dialogs.ShowDialog(typeof(Work.Views.Dialogs.ChangePasswordDialog)));
        LogoutCommand = new RelayCommand(() => LogoutRequested?.Invoke(this, EventArgs.Empty));
    }
}
