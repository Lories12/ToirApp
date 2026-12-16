using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Work.Models;
using Work.Views.Dialogs;
using Work.Views.Windows;

namespace Work.Services;

public sealed class DatabaseAuthService : IAuthService
{
    public bool IsAuthenticated { get; private set; }
    public long? CurrentUserId { get; private set; }

    public async Task<bool> AuthenticateAsync(string email, string password)
    {
        CurrentUserId = null;
        IsAuthenticated = false;
        await using var context = new DBContext();
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == email.Trim() && x.IsActive);

        if (user is null) return false;

        var valid = false;
        if (user.PasswordHash == password)
        {
            valid = true;
        }
        else if (user.PasswordHash.StartsWith("$2", StringComparison.Ordinal))
        {
            valid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        }

        IsAuthenticated = valid;
        CurrentUserId = valid ? user.Id : null;
        return valid;
    }

    public void Logout()
    {
        IsAuthenticated = false;
        CurrentUserId = null;
    }
}

public sealed class MockNavigationService : INavigationService
{
    public event EventHandler<NavigationEventArgs>? PageChanged;

    public void Navigate<TPage>() => Navigate(typeof(TPage));

    public void Navigate(Type pageType) => PageChanged?.Invoke(this, new NavigationEventArgs(pageType));
}

public sealed class MockCacheService : ICacheService
{
    private readonly Dictionary<string, object?> _cache = new();

    public void Set<T>(string key, T value) => _cache[key] = value;

    public bool TryGet<T>(string key, out T? value)
    {
        if (_cache.TryGetValue(key, out var cached) && cached is T typed)
        {
            value = typed;
            return true;
        }
        value = default;
        return false;
    }

    public void Remove(string key) => _cache.Remove(key);
}

public sealed class MockNotificationService : INotificationService
{
    private readonly ObservableCollection<string> _notifications = new()
    {
        "До планового ТО 16К20 осталось 3 дня",
        "Остаток масла И-20 снизился до 200 л",
        "Новая заявка Z-2027-0014 создана мастером цеха"
    };

    public event EventHandler<IReadOnlyList<string>>? NotificationsChanged;

    public IReadOnlyList<string> Notifications => _notifications;

    public void Add(string message)
    {
        _notifications.Insert(0, message);
        NotificationsChanged?.Invoke(this, Notifications);
    }

    public void Clear()
    {
        _notifications.Clear();
        NotificationsChanged?.Invoke(this, Notifications);
    }
}

public sealed class MockDialogService : IDialogService
{
    private readonly IServiceProvider _services;

    public MockDialogService(IServiceProvider services) => _services = services;

    public bool Confirm(string title, string message)
    {
        return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }

    public void ShowNotifications(IReadOnlyList<string> notifications)
    {
        var panel = new StackPanel { Margin = new Thickness(20) };
        panel.Children.Add(new TextBlock
        {
            Text = "Уведомления",
            FontSize = 20,
            FontWeight = FontWeights.SemiBold,
            Margin = new Thickness(0, 0, 0, 12)
        });

        if (notifications.Count == 0)
        {
            panel.Children.Add(new TextBlock { Text = "Нет новых уведомлений." });
        }
        else
        {
            foreach (var notification in notifications)
                panel.Children.Add(new Border
                {
                    BorderBrush = System.Windows.Media.Brushes.LightGray,
                    BorderThickness = new Thickness(0, 0, 0, 1),
                    Padding = new Thickness(8),
                    Child = new TextBlock { Text = notification, TextWrapping = TextWrapping.Wrap }
                });
        }

        var window = new Window
        {
            Title = "Уведомления",
            Width = 420,
            Height = 330,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Owner = Application.Current.MainWindow,
            Content = new ScrollViewer { Content = panel }
        };
        window.ShowDialog();
    }

    public void ShowError(string message, string errorCode = "MOCK_ERROR")
    {
        var dialog = _services.GetRequiredService<ErrorDialog>();
        if (dialog.DataContext is Work.ViewModels.ErrorDialogViewModel viewModel)
        {
            viewModel.Message = message;
            viewModel.ErrorCode = errorCode;
        }
        dialog.Owner = Application.Current.MainWindow;
        dialog.ShowDialog();
    }

    public bool? ShowDialog(Type dialogType)
    {
        if (!typeof(Window).IsAssignableFrom(dialogType)) return null;
        var dialog = _services.GetService(dialogType) as Window;
        if (dialog is null) return null;
        dialog.Owner = Application.Current.MainWindow;

        if (dialog is ProfileDialog && dialog.DataContext is Work.ViewModels.ProfileDialogViewModel profile)
        {
            profile.LogoutRequested += (_, _) =>
            {
                _services.GetRequiredService<IAuthService>().Logout();
                dialog.Close();

                var mainWindow = Application.Current.MainWindow;
                if (mainWindow is not null && mainWindow != dialog)
                    mainWindow.Hide();

                var loginWindow = _services.GetRequiredService<LoginWindow>();
                loginWindow.DataContext = _services.GetRequiredService<Work.ViewModels.LoginWindowViewModel>();
                Application.Current.MainWindow = loginWindow;
                loginWindow.Show();
            };
        }

        return dialog.ShowDialog();
    }

    public void ShowWindow(Type windowType)
    {
        if (!typeof(Window).IsAssignableFrom(windowType)) return;
        var window = _services.GetService(windowType) as Window;
        if (window is null) return;
        window.Owner = Application.Current.MainWindow;
        window.Show();
    }
}
