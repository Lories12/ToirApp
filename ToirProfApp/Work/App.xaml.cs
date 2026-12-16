using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Work.Services;
using Work.ViewModels;
using Work.Views.Dialogs;
using Work.Views.Pages;
using Work.Views.Windows;

namespace Work;

public partial class App : Application
{
    private ServiceProvider? _services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

        var services = new ServiceCollection();
        services.AddSingleton<MockNavigationService>();
        services.AddSingleton<INavigationService>(provider => provider.GetRequiredService<MockNavigationService>());
        services.AddSingleton<IAuthService, DatabaseAuthService>();
        services.AddSingleton<ICacheService, MockCacheService>();
        services.AddSingleton<INotificationService, MockNotificationService>();
        services.AddSingleton<IApiClient, MockApiClient>();
        services.AddSingleton<IDatabaseService, DatabaseService>();
        services.AddSingleton<IDialogService, MockDialogService>();

        services.AddSingleton<LoginWindow>();
        services.AddTransient<MainWindow>();
        services.AddTransient<EquipmentCardWindow>();
        services.AddTransient<WorkOrderCardWindow>();
        services.AddTransient<PhotoViewerWindow>();
        services.AddTransient<ReportPreviewWindow>();
        services.AddTransient<DashboardPage>();
        services.AddTransient<EquipmentListPage>();
        services.AddTransient<WorkOrdersPage>();
        services.AddTransient<SchedulePage>();
        services.AddTransient<TeamsPage>();
        services.AddTransient<MaterialsPage>();
        services.AddTransient<ReportsPage>();
        services.AddTransient<ChangePasswordDialog>();
        services.AddTransient<ProfileDialog>();
        services.AddTransient<EquipmentEditDialog>();
        services.AddTransient<ChangeStatusDialog>();
        services.AddTransient<WorkOrderCreateDialog>();
        services.AddTransient<AssignTeamDialog>();
        services.AddTransient<MaterialWriteOffDialog>();
        services.AddTransient<CloseWorkOrderDialog>();
        services.AddTransient<CancelWorkOrderDialog>();
        services.AddTransient<ScheduleEntryDialog>();
        services.AddTransient<MaterialCardDialog>();
        services.AddTransient<MaterialOrderRequestDialog>();
        services.AddTransient<ConfirmDialog>();
        services.AddTransient<ErrorDialog>();
        services.AddSingleton<LoginWindowViewModel>();
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<EquipmentCardWindowViewModel>();
        services.AddTransient<WorkOrderCardWindowViewModel>();
        services.AddTransient<PhotoViewerWindowViewModel>();
        services.AddTransient<ReportPreviewWindowViewModel>();
        services.AddTransient<DashboardPageViewModel>();
        services.AddTransient<EquipmentListPageViewModel>();
        services.AddTransient<WorkOrdersPageViewModel>();
        services.AddTransient<SchedulePageViewModel>();
        services.AddTransient<TeamsPageViewModel>();
        services.AddTransient<MaterialsPageViewModel>();
        services.AddTransient<ReportsPageViewModel>();
        services.AddTransient<ChangePasswordDialogViewModel>();
        services.AddTransient<ProfileDialogViewModel>();
        services.AddTransient<EquipmentEditDialogViewModel>();
        services.AddTransient<ChangeStatusDialogViewModel>();
        services.AddTransient<WorkOrderCreateDialogViewModel>();
        services.AddTransient<AssignTeamDialogViewModel>();
        services.AddTransient<MaterialWriteOffDialogViewModel>();
        services.AddTransient<CloseWorkOrderDialogViewModel>();
        services.AddTransient<CancelWorkOrderDialogViewModel>();
        services.AddTransient<ScheduleEntryDialogViewModel>();
        services.AddTransient<MaterialCardDialogViewModel>();
        services.AddTransient<MaterialOrderRequestDialogViewModel>();
        services.AddTransient<ConfirmDialogViewModel>();
        services.AddTransient<ErrorDialogViewModel>();
        _services = services.BuildServiceProvider();

        var loginWindow = _services.GetRequiredService<LoginWindow>();
        var loginViewModel = _services.GetRequiredService<LoginWindowViewModel>();
        loginViewModel.LoginSucceeded += (_, _) =>
        {
            var mainWindow = _services.GetRequiredService<MainWindow>();
            loginWindow.Hide();
            MainWindow = mainWindow;
            mainWindow.Show();
        };

        MainWindow = loginWindow;
        loginWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        ShowError(e.Exception);
        e.Handled = true;
        Shutdown(-1);
    }

    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
            Dispatcher.Invoke(() => ShowError(exception));
    }

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        e.SetObserved();
        Dispatcher.BeginInvoke(() => ShowError(e.Exception));
    }

    private static void ShowError(Exception exception) => MessageBox.Show(
        $"Произошла непредвиденная ошибка:\n{exception.Message}",
        "Ошибка приложения",
        MessageBoxButton.OK,
        MessageBoxImage.Error);
}
