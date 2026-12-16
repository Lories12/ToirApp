namespace Work.Services;

public interface INotificationService
{
    event EventHandler<IReadOnlyList<string>>? NotificationsChanged;
    IReadOnlyList<string> Notifications { get; }
    void Add(string message);
    void Clear();
}
