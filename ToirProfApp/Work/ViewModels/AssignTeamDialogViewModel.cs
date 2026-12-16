using System.Collections.ObjectModel;
using Work.Infrastructure;
using Work.Models;
using Work.Services;

namespace Work.ViewModels;

public sealed class AssignTeamDialogViewModel : ObservableObject
{
    private readonly IDialogService _dialogs;
    private readonly IDatabaseService _database;

    public AssignTeamDialogViewModel(IDatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Teams = new ObservableCollection<RepairTeam>();
        AssignCommand = new RelayCommand(() => _dialogs.Confirm("Бригада назначена", "Назначение бригады сохранено в демонстрационном режиме."), () => SelectedTeam is not null);
        _ = LoadAsync();
    }

    public ObservableCollection<RepairTeam> Teams { get; }
    private RepairTeam? _selectedTeam;
    public RepairTeam? SelectedTeam
    {
        get => _selectedTeam;
        set
        {
            SetProperty(ref _selectedTeam, value);
            AssignCommand.RaiseCanExecuteChanged();
        }
    }
    public RelayCommand AssignCommand { get; }

    private async Task LoadAsync()
    {
        try
        {
            foreach (var team in await _database.LoadTeamsAsync()) Teams.Add(team);
        }
        catch (Exception exception)
        {
            _dialogs.ShowError($"Не удалось загрузить бригады: {exception.Message}", "DB_ASSIGN_TEAM");
        }
    }
}

