using System.Collections.ObjectModel;
using Microsoft.Win32;
using Work.Infrastructure;
using Work.Models;
using Work.Services;

namespace Work.ViewModels;

public sealed class WorkOrderCreateDialogViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private readonly IAuthService _auth;
    private Equipment? _equipment;
    private string _description = "";
    private string _priority = "Средний";
    private string _workType = "текущий";
    private MaintenanceType? _maintenanceType;
    private FailureCause? _failureCause;

    public WorkOrderCreateDialogViewModel(IDatabaseService database, IDialogService dialogs, IAuthService auth)
    {
        _database = database;
        _dialogs = dialogs;
        _auth = auth;
        EquipmentItems = new ObservableCollection<Equipment>();
        MaintenanceTypes = new ObservableCollection<MaintenanceType>();
        FailureCauses = new ObservableCollection<FailureCause>();
        Priorities = new ObservableCollection<string> { "Низкий", "Средний", "Высокий", "Критический" };
        WorkTypes = new ObservableCollection<string> { "плановая", "аварийная", "текущая" };
        AddPhotoCommand = new RelayCommand(AddPhoto);
        SaveCommand = new RelayCommand(async () => await SaveAsync(), CanSave);
        _ = LoadAsync();
    }

    public ObservableCollection<Equipment> EquipmentItems { get; }
    public ObservableCollection<MaintenanceType> MaintenanceTypes { get; }
    public ObservableCollection<FailureCause> FailureCauses { get; }
    public ObservableCollection<string> Priorities { get; }
    public ObservableCollection<string> WorkTypes { get; }
    public Equipment? Equipment { get => _equipment; set { SetProperty(ref _equipment, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public MaintenanceType? SelectedMaintenanceType { get => _maintenanceType; set { SetProperty(ref _maintenanceType, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public string Description { get => _description; set { SetProperty(ref _description, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public string Priority { get => _priority; set => SetProperty(ref _priority, value); }
    public string WorkType { get => _workType; set { SetProperty(ref _workType, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public FailureCause? FailureCause { get => _failureCause; set => SetProperty(ref _failureCause, value); }
    public RelayCommand AddPhotoCommand { get; }
    public RelayCommand SaveCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            foreach (var item in await _database.LoadEquipmentAsync()) EquipmentItems.Add(item);
            foreach (var item in await _database.LoadMaintenanceTypesAsync()) MaintenanceTypes.Add(item);
            foreach (var item in await _database.LoadFailureCausesAsync()) FailureCauses.Add(item);
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить справочники заявки: {exception.Message}", "DB_WORKORDER_EDIT");
        }
    }

    private void AddPhoto()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выбрать фото заявки",
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
            Multiselect = true
        };
        dialog.ShowDialog();
    }

    private bool CanSave()
        => Equipment is not null
            && !string.IsNullOrWhiteSpace(Description)
            && (WorkType != "плановая" || SelectedMaintenanceType is not null);

    private async Task SaveAsync()
    {
        try
        {
            if (!CanSave())
                throw new InvalidOperationException("Укажите оборудование, описание и вид ТО для плановой заявки.");

            var userId = _auth.CurrentUserId;
            if (userId is null)
                throw new InvalidOperationException("Сессия пользователя завершена. Войдите в систему повторно.");

            var statuses = await _database.LoadWorkOrderStatusesAsync();
            var createdStatus = statuses.FirstOrDefault(x =>
                x.Code.Contains("created", StringComparison.OrdinalIgnoreCase)
                || x.Code.Contains("new", StringComparison.OrdinalIgnoreCase)
                || x.Code.Contains("open", StringComparison.OrdinalIgnoreCase)
                || x.Code.Contains("register", StringComparison.OrdinalIgnoreCase)
                || x.Name.Contains("создан", StringComparison.OrdinalIgnoreCase)
                || x.Name.Contains("нов", StringComparison.OrdinalIgnoreCase)
                || x.Name.Contains("открыт", StringComparison.OrdinalIgnoreCase));
            if (createdStatus is null)
                throw new InvalidOperationException("В справочнике не найден статус \"Создана\".");

            var priorityCode = Priority switch
            {
                "Низкий" => "low",
                "Средний" => "medium",
                "Высокий" => "high",
                "Критический" => "critical",
                _ => throw new InvalidOperationException("Выбрано неизвестное значение приоритета.")
            };
            var workTypeCode = WorkType switch
            {
                "плановая" => "planned",
                "аварийная" => "emergency",
                "текущая" => "current",
                _ => throw new InvalidOperationException("Выбран неизвестный тип заявки.")
            };

            var now = DateTime.UtcNow;
            var masterId = await _database.GetWorkshopMasterIdAsync(Equipment!.Id, userId);
            await _database.SaveWorkOrderAsync(new WorkOrder
            {
                Number = $"Z-{now:yyyy-HHmmssfffffff}",
                Type = workTypeCode,
                Priority = priorityCode,
                StatusId = createdStatus.Id,
                EquipmentId = Equipment.Id,
                MaintenanceTypeId = SelectedMaintenanceType?.Id,
                MasterId = masterId,
                CreatedBy = userId.Value,
                FailureCauseId = FailureCause?.Id,
                FailureReason = workTypeCode == "emergency" ? Description.Trim() : null,
                Description = Description.Trim(),
                CreatedAt = DateTime.UtcNow
            });
            _dialogs.Confirm("Заявка создана", "Новая заявка сохранена в базе данных.");
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось создать заявку. Подробности: {exception.GetBaseException().Message}", "DB_WORKORDER_SAVE");
        }
    }
}

