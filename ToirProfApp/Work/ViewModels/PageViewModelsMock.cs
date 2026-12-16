using System.Collections.ObjectModel;
using Work.Infrastructure;
using Work.Models;
using Work.Services;

namespace Work.ViewModels;

public sealed class DashboardPageViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private int _openWorkOrders;
    private int _equipmentInWork;
    private int _lowStock;
    private int _upcomingMaintenance;
    private int _equipmentInRepair;
    private int _equipmentIdle;
    private string _updatedAtText = "Обновлено: —";

    public DashboardPageViewModel(INavigationService navigation, IDialogService dialogs, IDatabaseService database)
    {
        _database = database;
        _dialogs = dialogs;
        WorkOrders = new ObservableCollection<WorkOrderDto>();
        Schedule = new ObservableCollection<ScheduleDto>();
        OpenEquipmentCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.EquipmentListPage>());
        OpenWorkOrdersCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.WorkOrdersPage>());
        OpenScheduleCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.SchedulePage>());
        OpenMaterialsCommand = new RelayCommand(() => navigation.Navigate<Work.Views.Pages.MaterialsPage>());
        _ = LoadAsync();
    }

    public ObservableCollection<WorkOrderDto> WorkOrders { get; }
    public ObservableCollection<ScheduleDto> Schedule { get; }
    public int OpenWorkOrders { get => _openWorkOrders; private set => SetProperty(ref _openWorkOrders, value); }
    public int EquipmentInWork { get => _equipmentInWork; private set => SetProperty(ref _equipmentInWork, value); }
    public int LowStock { get => _lowStock; private set => SetProperty(ref _lowStock, value); }
    public int UpcomingMaintenance { get => _upcomingMaintenance; private set => SetProperty(ref _upcomingMaintenance, value); }
    public int EquipmentInRepair { get => _equipmentInRepair; private set => SetProperty(ref _equipmentInRepair, value); }
    public int EquipmentIdle { get => _equipmentIdle; private set => SetProperty(ref _equipmentIdle, value); }
    public string UpdatedAtText { get => _updatedAtText; private set => SetProperty(ref _updatedAtText, value); }
    public RelayCommand OpenEquipmentCommand { get; }
    public RelayCommand OpenWorkOrdersCommand { get; }
    public RelayCommand OpenScheduleCommand { get; }
    public RelayCommand OpenMaterialsCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            var equipment = await _database.LoadEquipmentAsync();
            var workOrders = await _database.LoadWorkOrdersAsync();
            var schedules = await _database.LoadSchedulesAsync();
            var materials = await _database.LoadMaterialsAsync();

            OpenWorkOrders = workOrders.Count(x => x.Status.Code is not ("closed" or "cancelled" or "закрыта" or "отменена"));
            EquipmentInWork = equipment.Count(x => x.Status.Name.Contains("работ", StringComparison.OrdinalIgnoreCase));
            EquipmentInRepair = equipment.Count(x => x.Status.Name.Contains("ремонт", StringComparison.OrdinalIgnoreCase));
            EquipmentIdle = equipment.Count(x => x.Status.Name.Contains("просто", StringComparison.OrdinalIgnoreCase));
            LowStock = materials.Count(x => x.StockQty < x.MinStockQty);
            UpcomingMaintenance = schedules.Count(x => x.Status != "cancelled" && x.PlannedDate >= DateOnly.FromDateTime(DateTime.Today) && x.PlannedDate <= DateOnly.FromDateTime(DateTime.Today.AddDays(30)));
            UpdatedAtText = $"Обновлено: {DateTime.Now:HH:mm}";

            WorkOrders.Clear();
            foreach (var order in workOrders.Where(x => x.Status.Code is not ("closed" or "cancelled" or "закрыта" or "отменена")).Take(10))
            {
                WorkOrders.Add(new WorkOrderDto
                {
                    Number = order.Number,
                    EquipmentName = order.Equipment.Name,
                    MaintenanceType = order.MaintenanceType?.Code ?? order.Type,
                    Priority = order.Priority,
                    Status = order.Status.Name,
                    TeamName = order.WorkOrderAssignment?.Team?.Name ?? "Не назначена",
                    CreatedAt = order.CreatedAt,
                    PlannedEndAt = order.PlannedEnd?.ToUniversalTime()
                });
            }

            Schedule.Clear();
            foreach (var item in schedules.Where(x => x.PlannedDate >= DateOnly.FromDateTime(DateTime.Today)).Take(10))
            {
                Schedule.Add(new ScheduleDto
                {
                    PlannedDate = item.PlannedDate.ToDateTime(TimeOnly.MinValue),
                    EquipmentName = item.Equipment.Name,
                    MaintenanceType = item.MaintenanceType.Code,
                    TeamName = item.Team?.Name ?? "Не назначена",
                    Status = item.Status
                });
            }
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить данные обзора: {exception.Message}", "DB_DASHBOARD");
        }
    }
}

public sealed class EquipmentListPageViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private readonly List<EquipmentDto> _allItems = new();
    private string _searchText = "";
    private string? _selectedStatus;
    private Workshop? _selectedWorkshop;
    private int _totalEquipment;
    private int _equipmentInWork;
    private int _equipmentInRepair;
    private int _equipmentIdle;

    public EquipmentListPageViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Items = new ObservableCollection<EquipmentDto>();
        Statuses = new ObservableCollection<string>();
        Workshops = new ObservableCollection<Workshop>();
        AddCommand = new RelayCommand(() => _dialogs.ShowDialog(typeof(Work.Views.Dialogs.EquipmentEditDialog)));
        OpenCommand = new RelayCommand(() => _dialogs.ShowWindow(typeof(Work.Views.Windows.EquipmentCardWindow)));
        ResetCommand = new RelayCommand(ResetFilters);
        _ = LoadAsync();
    }

    public ObservableCollection<EquipmentDto> Items { get; }
    public ObservableCollection<string> Statuses { get; }
    public ObservableCollection<Workshop> Workshops { get; }
    public int TotalEquipment { get => _totalEquipment; private set => SetProperty(ref _totalEquipment, value); }
    public int EquipmentInWork { get => _equipmentInWork; private set => SetProperty(ref _equipmentInWork, value); }
    public int EquipmentInRepair { get => _equipmentInRepair; private set => SetProperty(ref _equipmentInRepair, value); }
    public int EquipmentIdle { get => _equipmentIdle; private set => SetProperty(ref _equipmentIdle, value); }
    public string SearchText { get => _searchText; set { if (SetPropertyWithChanged(ref _searchText, value)) ApplyFilters(); } }
    public string? SelectedStatus { get => _selectedStatus; set { if (SetPropertyWithChanged(ref _selectedStatus, value)) ApplyFilters(); } }
    public Workshop? SelectedWorkshop { get => _selectedWorkshop; set { if (SetPropertyWithChanged(ref _selectedWorkshop, value)) ApplyFilters(); } }
    public RelayCommand AddCommand { get; }
    public RelayCommand OpenCommand { get; }
    public RelayCommand ResetCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            var equipment = await _database.LoadEquipmentAsync();
            var statuses = await _database.LoadEquipmentStatusesAsync();
            var workshops = await _database.LoadWorkshopsAsync();

            foreach (var status in statuses) Statuses.Add(status.Name);
            foreach (var workshop in workshops) Workshops.Add(workshop);

            _allItems.Clear();
            foreach (var item in equipment)
            {
                _allItems.Add(new EquipmentDto
                {
                    InventoryNumber = item.InventoryNumber,
                    Name = item.Name,
                    Model = item.Model.Name,
                    Location = item.Workshop.Name,
                    CommissionedAt = item.CommissionedDate.ToDateTime(TimeOnly.MinValue),
                    Status = item.Status.Name,
                    LastMaintenanceAt = null
                });
            }

            TotalEquipment = equipment.Count;
            EquipmentInWork = equipment.Count(x => x.Status.Name.Contains("работ", StringComparison.OrdinalIgnoreCase));
            EquipmentInRepair = equipment.Count(x => x.Status.Name.Contains("ремонт", StringComparison.OrdinalIgnoreCase));
            EquipmentIdle = equipment.Count(x => x.Status.Name.Contains("просто", StringComparison.OrdinalIgnoreCase));
            ApplyFilters();
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить оборудование: {exception.Message}", "DB_EQUIPMENT");
        }
    }

    private void ResetFilters()
    {
        SearchText = "";
        SelectedStatus = null;
        SelectedWorkshop = null;
    }

    private void ApplyFilters()
    {
        Items.Clear();
        foreach (var item in _allItems.Where(x =>
            (string.IsNullOrWhiteSpace(SearchText) || x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || x.InventoryNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || x.Model.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            && (SelectedStatus is null || x.Status == SelectedStatus)
            && (SelectedWorkshop is null || x.Location == SelectedWorkshop.Name)))
            Items.Add(item);
    }
}

public sealed class WorkOrdersPageViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private readonly List<WorkOrderDto> _allItems = new();
    private string _searchText = "";
    private string? _selectedStatus;
    private string? _selectedPriority;
    private DateTime? _selectedCreatedDate;
    private int _newCount;
    private int _inProgressCount;
    private int _waitingMaterialsCount;
    private int _overdueCount;

    public WorkOrdersPageViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Items = new ObservableCollection<WorkOrderDto>();
        Statuses = new ObservableCollection<string>();
        Priorities = new ObservableCollection<string>{"Низкий","Средний","Высокий","Критический"};
        CreateCommand = new RelayCommand(() => _dialogs.ShowDialog(typeof(Work.Views.Dialogs.WorkOrderCreateDialog)));
        OpenCommand = new RelayCommand(() => _dialogs.ShowWindow(typeof(Work.Views.Windows.WorkOrderCardWindow)));
        ResetCommand = new RelayCommand(ResetFilters);
        _ = LoadAsync();
    }

    public ObservableCollection<WorkOrderDto> Items { get; }
    public ObservableCollection<string> Statuses { get; }
    public ObservableCollection<string> Priorities { get; }
    public int NewCount { get => _newCount; private set => SetProperty(ref _newCount, value); }
    public int InProgressCount { get => _inProgressCount; private set => SetProperty(ref _inProgressCount, value); }
    public int WaitingMaterialsCount { get => _waitingMaterialsCount; private set => SetProperty(ref _waitingMaterialsCount, value); }
    public int OverdueCount { get => _overdueCount; private set => SetProperty(ref _overdueCount, value); }
    public string SearchText { get => _searchText; set { if(SetPropertyWithChanged(ref _searchText,value)) ApplyFilters(); } }
    public string? SelectedStatus { get => _selectedStatus; set { if(SetPropertyWithChanged(ref _selectedStatus,value)) ApplyFilters(); } }
    public string? SelectedPriority { get => _selectedPriority; set { if(SetPropertyWithChanged(ref _selectedPriority,value)) ApplyFilters(); } }
    public DateTime? SelectedCreatedDate { get => _selectedCreatedDate; set { if(SetPropertyWithChanged(ref _selectedCreatedDate,value)) ApplyFilters(); } }
    public RelayCommand CreateCommand { get; }
    public RelayCommand ResetCommand { get; }
    public RelayCommand OpenCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            var statuses = await _database.LoadWorkOrderStatusesAsync();
            foreach (var status in statuses) Statuses.Add(status.Name);
            foreach (var order in await _database.LoadWorkOrdersAsync())
            {
                _allItems.Add(new WorkOrderDto
                {
                    Number = order.Number,
                    EquipmentName = order.Equipment.Name,
                    MaintenanceType = order.MaintenanceType?.Code ?? order.Type,
                    Description = order.Description,
                    Priority = order.Priority switch
                    {
                        "low" => "Низкий",
                        "medium" => "Средний",
                        "high" => "Высокий",
                        "critical" => "Критический",
                        _ => order.Priority
                    },
                    Status = order.Status.Name,
                    StatusCode = order.Status.Code,
                    TeamName = order.WorkOrderAssignment?.Team?.Name ?? "Не назначена",
                    CreatedAt = order.CreatedAt,
                    PlannedEndAt = order.PlannedEnd
                });
            }

            var now = DateTime.Now;
            NewCount = _allItems.Count(x => x.StatusCode == "created");
            InProgressCount = _allItems.Count(x => x.StatusCode == "in_progress");
            WaitingMaterialsCount = _allItems.Count(x => x.StatusCode == "waiting_materials");
            OverdueCount = _allItems.Count(x => x.PlannedEndAt is DateTime plannedEnd && plannedEnd < now && x.StatusCode is not ("done" or "closed" or "cancelled"));
            ApplyFilters();
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить заявки: {exception.Message}", "DB_WORKORDERS");
        }
    }

    private void ResetFilters()
    {
        SearchText = "";
        SelectedStatus = null;
        SelectedPriority = null;
        SelectedCreatedDate = null;
    }

    private void ApplyFilters()
    {
        Items.Clear();
        foreach (var item in _allItems.Where(x =>
            (string.IsNullOrWhiteSpace(SearchText) || x.Number.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || x.EquipmentName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || x.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            && (SelectedStatus is null || x.Status == SelectedStatus)
            && (SelectedPriority is null || x.Priority.Equals(SelectedPriority, StringComparison.OrdinalIgnoreCase))
            && (SelectedCreatedDate is null || x.CreatedAt.Date == SelectedCreatedDate.Value.Date)))
            Items.Add(item);
    }
}

public sealed class SchedulePageViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private readonly List<ScheduleDto> _allItems = new();
    private string _searchText = "";
    private Equipment? _selectedEquipment;
    private MaintenanceType? _selectedMaintenanceType;
    private RepairTeam? _selectedTeam;
    private DateTime? _selectedDate;

    public SchedulePageViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Items = new ObservableCollection<ScheduleDto>();
        EquipmentItems = new ObservableCollection<Equipment>();
        MaintenanceTypes = new ObservableCollection<MaintenanceType>();
        Teams = new ObservableCollection<RepairTeam>();
        AddCommand = new RelayCommand(() => _dialogs.ShowDialog(typeof(Work.Views.Dialogs.ScheduleEntryDialog)));
        CreateWorkOrderCommand = new RelayCommand(() => _dialogs.ShowDialog(typeof(Work.Views.Dialogs.WorkOrderCreateDialog)));
        ResetFiltersCommand = new RelayCommand(ResetFilters);
        _ = LoadAsync();
    }

    public ObservableCollection<ScheduleDto> Items { get; }
    public ObservableCollection<Equipment> EquipmentItems { get; }
    public ObservableCollection<MaintenanceType> MaintenanceTypes { get; }
    public ObservableCollection<RepairTeam> Teams { get; }
    public string SearchText { get => _searchText; set { if (SetPropertyWithChanged(ref _searchText, value)) ApplyFilters(); } }
    public Equipment? SelectedEquipment { get => _selectedEquipment; set { if (SetPropertyWithChanged(ref _selectedEquipment, value)) ApplyFilters(); } }
    public MaintenanceType? SelectedMaintenanceType { get => _selectedMaintenanceType; set { if (SetPropertyWithChanged(ref _selectedMaintenanceType, value)) ApplyFilters(); } }
    public RepairTeam? SelectedTeam { get => _selectedTeam; set { if (SetPropertyWithChanged(ref _selectedTeam, value)) ApplyFilters(); } }
    public DateTime? SelectedDate { get => _selectedDate; set { if (SetPropertyWithChanged(ref _selectedDate, value)) ApplyFilters(); } }
    public RelayCommand AddCommand { get; }
    public RelayCommand CreateWorkOrderCommand { get; }
    public RelayCommand ResetFiltersCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            foreach (var item in await _database.LoadEquipmentAsync()) EquipmentItems.Add(item);
            foreach (var item in await _database.LoadMaintenanceTypesAsync()) MaintenanceTypes.Add(item);
            foreach (var item in await _database.LoadTeamsAsync()) Teams.Add(item);
            foreach (var item in await _database.LoadSchedulesAsync())
            {
                _allItems.Add(new ScheduleDto
                {
                    PlannedDate = item.PlannedDate.ToDateTime(TimeOnly.MinValue),
                    EquipmentName = item.Equipment.Name,
                    MaintenanceType = item.MaintenanceType.Code,
                    TeamName = item.Team?.Name ?? "Не назначена",
                    Status = item.Status
                });
            }
            ApplyFilters();
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить график ТО: {exception.Message}", "DB_SCHEDULE");
        }
    }

    private void ApplyFilters()
    {
        Items.Clear();
        foreach (var item in _allItems.Where(x =>
            (string.IsNullOrWhiteSpace(SearchText) || x.EquipmentName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || x.MaintenanceType.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || x.TeamName.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            && (SelectedEquipment is null || x.EquipmentName == SelectedEquipment.Name)
            && (SelectedMaintenanceType is null || x.MaintenanceType == SelectedMaintenanceType.Code)
            && (SelectedTeam is null || x.TeamName == SelectedTeam.Name)
            && (SelectedDate is null || x.PlannedDate.Date == SelectedDate.Value.Date)))
            Items.Add(item);
    }

    private void ResetFilters()
    {
        SearchText = "";
        SelectedEquipment = null;
        SelectedMaintenanceType = null;
        SelectedTeam = null;
        SelectedDate = null;
    }
}

public sealed class TeamsPageViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;

    public TeamsPageViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Items = new ObservableCollection<TeamDto>();
        Specializations = new ObservableCollection<string>();
        _allTeams = new List<TeamDto>();
        OpenAssignmentCommand = new RelayCommand(() => dialogs.ShowDialog(typeof(Work.Views.Dialogs.AssignTeamDialog)));
        _ = LoadAsync();
    }

    public ObservableCollection<TeamDto> Items { get; }
    private readonly List<TeamDto> _allTeams;
    private string _searchText = "";
    private string? _selectedSpecialization;
    public ObservableCollection<string> Specializations { get; }
    public string SearchText { get => _searchText; set { if(SetPropertyWithChanged(ref _searchText,value)) ApplyTeamFilters(); } }
    public string? SelectedSpecialization { get => _selectedSpecialization; set { if(SetPropertyWithChanged(ref _selectedSpecialization,value)) ApplyTeamFilters(); } }
    public RelayCommand OpenAssignmentCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            var teams = await _database.LoadTeamsAsync();
            var specializations = await _database.LoadTeamSpecializationsAsync();
            foreach (var specialization in specializations) Specializations.Add(specialization.Name);
            foreach (var team in teams)
            {
                var dto = new TeamDto
                {
                    Name = team.Name,
                    Specialization = team.Specialization.Name,
                    MemberCount = team.Users.Count,
                    ActiveWorkOrders = team.WorkOrderAssignments.Count,
                    LoadPercent = Math.Min(100, team.WorkOrderAssignments.Count * 25)
                };
                _allTeams.Add(dto);
                Items.Add(dto);
            }
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить бригады: {exception.Message}", "DB_TEAMS");
        }
    }

    private void ApplyTeamFilters()
    {
        Items.Clear();
        foreach (var team in _allTeams.Where(x =>
            (string.IsNullOrWhiteSpace(SearchText) || x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || x.Specialization.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            && (SelectedSpecialization is null || x.Specialization == SelectedSpecialization)))
            Items.Add(team);
    }
}

public sealed class MaterialsPageViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;

    public MaterialsPageViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Items = new ObservableCollection<MaterialDto>();
        _allMaterials = new List<MaterialDto>();
        Warehouses = new ObservableCollection<string>();
        OpenCardCommand = new RelayCommand(() => _dialogs.ShowDialog(typeof(Work.Views.Dialogs.MaterialCardDialog)));
        RequestCommand = new RelayCommand(() => _dialogs.ShowDialog(typeof(Work.Views.Dialogs.MaterialOrderRequestDialog)));
        _ = LoadAsync();
    }

    public ObservableCollection<MaterialDto> Items { get; }
    private readonly List<MaterialDto> _allMaterials;
    private string _searchText = "";
    private string? _selectedWarehouse;
    private int _positionsOnStock;
    private int _lowStock;
    private int _requests;
    public ObservableCollection<string> Warehouses { get; }
    public string SearchText { get => _searchText; set { if(SetPropertyWithChanged(ref _searchText,value)) ApplyMaterialFilters(); } }
    public string? SelectedWarehouse { get => _selectedWarehouse; set { if(SetPropertyWithChanged(ref _selectedWarehouse,value)) ApplyMaterialFilters(); } }
    public int PositionsOnStock { get => _positionsOnStock; private set => SetProperty(ref _positionsOnStock,value); }
    public int LowStock { get => _lowStock; private set => SetProperty(ref _lowStock,value); }
    public int Requests { get => _requests; private set => SetProperty(ref _requests,value); }
    public RelayCommand OpenCardCommand { get; }
    public RelayCommand RequestCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            var materials = await _database.LoadMaterialsAsync();
            var warehouses = await _database.LoadWarehousesAsync();
            foreach (var warehouse in warehouses) Warehouses.Add(warehouse.Name);
            PositionsOnStock = materials.Count;
            LowStock = materials.Count(x => x.StockQty < x.MinStockQty);
            Requests = 0;
            foreach (var material in materials)
            {
                var dto = new MaterialDto
                {
                    Code = material.Code,
                    Name = material.Name,
                    Unit = material.Unit.ShortName,
                    StockBalance = material.StockQty,
                    MinimumBalance = material.MinStockQty,
                    WarehouseName = material.Warehouse.Name,
                    StockStatus = material.StockQty < material.MinStockQty ? "Ниже минимума" : "Достаточно"
                };
                _allMaterials.Add(dto);
                Items.Add(dto);
            }
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить материалы: {exception.Message}", "DB_MATERIALS");
        }
    }

    private void ApplyMaterialFilters()
    {
        Items.Clear();
        foreach (var item in _allMaterials.Where(x =>
            (string.IsNullOrWhiteSpace(SearchText) || x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || x.Code.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            && (SelectedWarehouse is null || x.WarehouseName == SelectedWarehouse)))
            Items.Add(item);
    }
}

public sealed class ReportsPageViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private int _equipmentCount;
    private int _workOrdersInPeriod;
    private decimal _downtimeHours;
    private decimal _averageExecution;
    private int _completed;
    private int _inProgress;
    private int _overdue;

    public ReportsPageViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Items = new ObservableCollection<ReportMetricDto>();
        ReportTypes = new ObservableCollection<string>{"Сводка по цеху","Отчёт по простоям","Отчёт по заявкам","Отчёт по материалам"};
        Workshops = new ObservableCollection<Workshop>();
        GenerateCommand = new RelayCommand(() => _dialogs.ShowWindow(typeof(Work.Views.Windows.ReportPreviewWindow)));
        ExportPdfCommand = new RelayCommand(ExportPdf, () => Items.Count > 0);
        _ = LoadAsync();
    }

    public ObservableCollection<ReportMetricDto> Items { get; }
    public ObservableCollection<string> ReportTypes { get; }
    public ObservableCollection<Workshop> Workshops { get; }
    public int EquipmentCount { get => _equipmentCount; private set => SetProperty(ref _equipmentCount,value); }
    public int WorkOrdersInPeriod { get => _workOrdersInPeriod; private set => SetProperty(ref _workOrdersInPeriod,value); }
    public decimal DowntimeHours { get => _downtimeHours; private set => SetProperty(ref _downtimeHours,value); }
    public decimal AverageExecution { get => _averageExecution; private set => SetProperty(ref _averageExecution,value); }
    public int Completed { get => _completed; private set => SetProperty(ref _completed,value); }
    public int InProgress { get => _inProgress; private set => SetProperty(ref _inProgress,value); }
    public int Overdue { get => _overdue; private set => SetProperty(ref _overdue,value); }
    public RelayCommand GenerateCommand { get; }
    public RelayCommand ExportPdfCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            var equipment = await _database.LoadEquipmentAsync();
            var workOrders = await _database.LoadWorkOrdersAsync();
            var workshops = await _database.LoadWorkshopsAsync();
            foreach (var workshop in workshops) Workshops.Add(workshop);

            EquipmentCount = equipment.Count;
            Completed = workOrders.Count(x => x.Status.Name.Contains("выполн", StringComparison.OrdinalIgnoreCase) || x.Status.Name.Contains("закры", StringComparison.OrdinalIgnoreCase));
            InProgress = workOrders.Count(x => x.Status.Name.Contains("работ", StringComparison.OrdinalIgnoreCase));
            Overdue = workOrders.Count(x => x.PlannedEnd < DateTime.Now && x.Status.Name is not ("Закрыта" or "Отменена"));
            WorkOrdersInPeriod = workOrders.Count;
            DowntimeHours = workOrders.Sum(x => x.DowntimeHours ?? 0);
            var closed = workOrders.Where(x => x.ActualStart.HasValue && x.ActualEnd.HasValue).ToList();
            AverageExecution = closed.Count == 0 ? 0 : closed.Average(x => (decimal)(x.ActualEnd!.Value - x.ActualStart!.Value).TotalHours);

            Items.Clear();
            Items.Add(new ReportMetricDto { Metric="Общее число оборудования", Value=EquipmentCount.ToString(), Change="0" });
            Items.Add(new ReportMetricDto { Metric="Выполненные заявки", Value=Completed.ToString(), Change="0" });
            Items.Add(new ReportMetricDto { Metric="Заявки в работе", Value=InProgress.ToString(), Change="0" });
            Items.Add(new ReportMetricDto { Metric="Просроченные заявки", Value=Overdue.ToString(), Change="0" });
            ExportPdfCommand.RaiseCanExecuteChanged();
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить данные отчёта: {exception.Message}", "DB_REPORTS");
        }
    }

    private void ExportPdf()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog { Title="Экспорт отчёта в PDF", Filter="PDF (*.pdf)|*.pdf", DefaultExt=".pdf", AddExtension=true, FileName="toir-report.pdf" };
        if (dialog.ShowDialog() == true)
        {
            try
            {
                ReportExportService.ExportPdf(dialog.FileName, "Отчёт по техническому обслуживанию", Items.Select(x => (x.Metric, x.Value, x.Change)));
            }
            catch (Exception exception)
            {
                _dialogs.ShowError($"Не удалось экспортировать отчёт в PDF: {exception.GetBaseException().Message}", "REPORT_PDF_EXPORT");
            }
        }
    }
}
