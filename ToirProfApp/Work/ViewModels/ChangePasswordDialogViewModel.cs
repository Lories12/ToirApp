using Work.Infrastructure;
using Work.Models;
using Work.Services;

namespace Work.ViewModels;

public sealed class ChangePasswordDialogViewModel : ObservableObject
{
    private readonly IDialogService _dialogs;
    private string _currentPassword = "";
    private string _newPassword = "";
    private string _confirmPassword = "";

    public ChangePasswordDialogViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;
        SaveCommand = new RelayCommand(Save, CanSave);
    }

    public string CurrentPassword { get => _currentPassword; set { SetProperty(ref _currentPassword, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public string NewPassword { get => _newPassword; set { SetProperty(ref _newPassword, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public string ConfirmPassword { get => _confirmPassword; set { SetProperty(ref _confirmPassword, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public RelayCommand SaveCommand { get; }

    private bool CanSave() => NewPassword.Length >= 8 && NewPassword == ConfirmPassword && !string.IsNullOrWhiteSpace(CurrentPassword);

    private void Save()
    {
        if (NewPassword != ConfirmPassword)
        {
            _dialogs.ShowError("Новый пароль и подтверждение не совпадают.", "PASSWORD_CONFIRM");
            return;
        }

        if (NewPassword.Length < 8)
        {
            _dialogs.ShowError("Новый пароль должен содержать не менее 8 символов.", "PASSWORD_LENGTH");
            return;
        }

        _dialogs.Confirm("Пароль изменён", "Новый пароль принят в демонстрационном режиме.");
    }
}

