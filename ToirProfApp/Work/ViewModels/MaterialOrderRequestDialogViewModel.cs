using System.Collections.ObjectModel;
using Work.Infrastructure;
using Work.Models;
using Work.Services;

namespace Work.ViewModels;

public sealed class MaterialOrderRequestDialogViewModel : ObservableObject
{
    private readonly IDatabaseService _database;
    private readonly IDialogService _dialogs;
    private readonly IAuthService _auth;
    private Material? _selectedMaterial;
    private decimal _quantity;
    private string _comment = "";

    public MaterialOrderRequestDialogViewModel(IDatabaseService database, IDialogService dialogs, IAuthService auth)
    {
        _database = database;
        _dialogs = dialogs;
        _auth = auth;
        Materials = new ObservableCollection<Material>();
        SubmitCommand = new RelayCommand(async () => await SubmitAsync(), () => SelectedMaterial is not null && Quantity > 0);
        _ = LoadAsync();
    }

    public ObservableCollection<Material> Materials { get; }
    public Material? SelectedMaterial
    {
        get => _selectedMaterial;
        set
        {
            SetProperty(ref _selectedMaterial, value);
            SubmitCommand.RaiseCanExecuteChanged();
        }
    }
    public decimal Quantity
    {
        get => _quantity;
        set
        {
            SetProperty(ref _quantity, value);
            SubmitCommand.RaiseCanExecuteChanged();
        }
    }
    public string Comment { get => _comment; set => SetProperty(ref _comment, value); }
    public RelayCommand SubmitCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            foreach (var item in await _database.LoadMaterialsAsync()) Materials.Add(item);
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить материалы: {exception.Message}", "DB_MATERIAL_REQUEST");
        }
    }

    private async Task SubmitAsync()
    {
        try
        {
            var userId = _auth.CurrentUserId;
            if (userId is null)
                throw new InvalidOperationException("Сессия пользователя завершена. Войдите в систему повторно.");

            await _database.SaveMaterialRequestAsync(SelectedMaterial!.Code, Quantity, Comment, userId.Value);
            _dialogs.Confirm("Запрос отправлен", "Запрос на пополнение материала сохранён.");
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось сохранить запрос. Подробности: {exception.GetBaseException().Message}", "DB_MATERIAL_REQUEST_SAVE");
        }
    }
}
