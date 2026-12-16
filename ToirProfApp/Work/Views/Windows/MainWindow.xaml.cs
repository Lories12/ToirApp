using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Work.Services;
using Work.ViewModels;

namespace Work.Views.Windows;

public partial class MainWindow : Window
{
    private readonly IServiceProvider _services;

    public MainWindow(
        MainWindowViewModel viewModel,
        INavigationService navigation,
        IServiceProvider services)
    {
        InitializeComponent();
        DataContext = viewModel;
        _services = services;

        navigation.Navigate<Work.Views.Pages.DashboardPage>();
        navigation.PageChanged += OnPageChanged;
        Closed += (_, _) => navigation.PageChanged -= OnPageChanged;

        DashboardButton.Command = viewModel.NavigateDashboardCommand;
        EquipmentButton.Command = viewModel.NavigateEquipmentCommand;
        WorkOrdersButton.Command = viewModel.NavigateWorkOrdersCommand;
        ScheduleButton.Command = viewModel.NavigateScheduleCommand;
        TeamsButton.Command = viewModel.NavigateTeamsCommand;
        MaterialsButton.Command = viewModel.NavigateMaterialsCommand;
        ReportsButton.Command = viewModel.NavigateReportsCommand;
        NotificationsButton.Command = viewModel.ShowNotificationsCommand;
        ProfileButton.Command = viewModel.ShowProfileCommand;
    }

    private void OnPageChanged(object? sender, NavigationEventArgs e)
    {
        var page = _services.GetService(e.PageType) as FrameworkElement;
        if (page is not null)
            PageFrame.Content = page;
    }
}
