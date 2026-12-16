using System.Collections.ObjectModel;
using Work.Infrastructure;
using Work.Models;
using Work.Services;

namespace Work.ViewModels;

public sealed class EquipmentEditDialogViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private string _name = "";
    private string _inventoryNumber = "";
    private string _serialNumber = "";
    private string _location = "";
    private Workshop? _selectedWorkshop;
    private EquipmentModel? _selectedModel;
    private EquipmentStatus? _selectedStatus;
    private DateTime _commissionedDate = DateTime.Today;

    public EquipmentEditDialogViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Workshops = new ObservableCollection<Workshop>();
        Models = new ObservableCollection<EquipmentModel>();
        Statuses = new ObservableCollection<EquipmentStatus>();
        SaveCommand = new RelayCommand(async () => await SaveAsync(), CanSave);
        CancelCommand = new RelayCommand(() => { });
        _ = LoadAsync();
    }

    public ObservableCollection<Workshop> Workshops { get; }
    public ObservableCollection<EquipmentModel> Models { get; }
    public ObservableCollection<EquipmentStatus> Statuses { get; }
    public string Name { get => _name; set { SetProperty(ref _name, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public string InventoryNumber { get => _inventoryNumber; set { SetProperty(ref _inventoryNumber, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public string SerialNumber { get => _serialNumber; set => SetProperty(ref _serialNumber, value); }
    public string Location { get => _location; set => SetProperty(ref _location, value); }
    public Workshop? SelectedWorkshop { get => _selectedWorkshop; set { SetProperty(ref _selectedWorkshop, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public EquipmentModel? SelectedModel { get => _selectedModel; set { SetProperty(ref _selectedModel, value); SaveCommand.RaiseCanExecuteChanged(); } }
    public EquipmentStatus? SelectedStatus { get => _selectedStatus; set => SetProperty(ref _selectedStatus, value); }
    public DateTime CommissionedDate { get => _commissionedDate; set => SetProperty(ref _commissionedDate, value); }
    public RelayCommand SaveCommand { get; }
    public RelayCommand CancelCommand { get; }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(InventoryNumber) && SelectedWorkshop is not null && SelectedModel is not null;

    private async Task LoadAsync()
    {
        try
        {
            foreach (var workshop in await _database.LoadWorkshopsAsync()) Workshops.Add(workshop);
            foreach (var model in await _database.LoadEquipmentModelsAsync()) Models.Add(model);
            foreach (var status in await _database.LoadEquipmentStatusesAsync()) Statuses.Add(status);
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить справочники оборудования: {exception.Message}", "DB_EQUIPMENT_EDIT");
        }
    }

    private async Task SaveAsync()
    {
        try
        {
            var equipment = new Equipment
            {
                InventoryNumber = InventoryNumber.Trim(),
                Name = Name.Trim(),
                ModelId = SelectedModel!.Id,
                SerialNumber = string.IsNullOrWhiteSpace(SerialNumber) ? null : SerialNumber.Trim(),
                WorkshopId = SelectedWorkshop!.Id,
                StatusId = SelectedStatus?.Id ?? 1,
                CommissionedDate = DateOnly.FromDateTime(CommissionedDate),
                IsCritical = false,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            await _database.SaveEquipmentAsync(equipment);
            _dialogs.Confirm("Оборудование сохранено", $"{equipment.InventoryNumber} успешно добавлено в реестр.");
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось сохранить оборудование: {exception.Message}", "DB_EQUIPMENT_SAVE");
        }
    }
}
