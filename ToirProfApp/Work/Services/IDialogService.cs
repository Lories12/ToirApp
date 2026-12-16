namespace Work.Services;

public interface IDialogService
{
    bool Confirm(string title, string message);
    void ShowError(string message, string errorCode = "MOCK_ERROR");
    void ShowNotifications(IReadOnlyList<string> notifications);
    bool? ShowDialog(Type dialogType);
    void ShowWindow(Type windowType);
}
