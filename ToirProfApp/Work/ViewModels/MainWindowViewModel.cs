using Work.Infrastructure;
using Work.Services;

namespace Work.ViewModels;

public sealed class MainWindowViewModel : ObservableObject
{
    public MainWindowViewModel(INavigationService navigation, IDialogService dialogs, INotificationService notifications)
    {
        NavigateDashboardCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.DashboardPage>());
        NavigateEquipmentCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.EquipmentListPage>());
        NavigateWorkOrdersCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.WorkOrdersPage>());
        NavigateScheduleCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.SchedulePage>());
        NavigateTeamsCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.TeamsPage>());
        NavigateMaterialsCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.MaterialsPage>());
        NavigateReportsCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.ReportsPage>());
        ShowProfileCommand = new RelayCommand(() => dialogs.ShowDialog(typeof(Work.Views.Dialogs.ProfileDialog)));
        ShowNotificationsCommand = new RelayCommand(() => dialogs.ShowNotifications(notifications.Notifications));
    }

    public RelayCommand NavigateDashboardCommand { get; }
    public RelayCommand NavigateEquipmentCommand { get; }
    public RelayCommand NavigateWorkOrdersCommand { get; }
    public RelayCommand NavigateScheduleCommand { get; }
    public RelayCommand NavigateTeamsCommand { get; }
    public RelayCommand NavigateMaterialsCommand { get; }
    public RelayCommand NavigateReportsCommand { get; }
    public RelayCommand ShowProfileCommand { get; }
    public RelayCommand ShowNotificationsCommand { get; }
}
