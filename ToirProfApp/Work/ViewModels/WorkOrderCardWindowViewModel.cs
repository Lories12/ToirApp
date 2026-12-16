using Work.Infrastructure;
using Work.Services;

namespace Work.ViewModels;

public sealed class WorkOrderCardWindowViewModel : ObservableObject
{
    private readonly IDialogService _dialogs;

    public WorkOrderCardWindowViewModel(IDialogService dialogs)
    {
        _dialogs = dialogs;
        AssignTeamCommand = new RelayCommand(() => dialogs.ShowDialog(typeof(Work.Views.Dialogs.AssignTeamDialog)));
        WriteOffCommand = new RelayCommand(() => dialogs.ShowDialog(typeof(Work.Views.Dialogs.MaterialWriteOffDialog)));
        CloseCommand = new RelayCommand(() =>
        {
            if (dialogs.Confirm("Приёмка работ", "Подтвердить выполнение и закрыть заявку?"))
                dialogs.ShowDialog(typeof(Work.Views.Dialogs.CloseWorkOrderDialog));
        });
        CancelCommand = new RelayCommand(() =>
        {
            if (dialogs.Confirm("Отмена заявки", "Отменить заявочную работу? Работы ещё не должны были начаться."))
                dialogs.ShowDialog(typeof(Work.Views.Dialogs.CancelWorkOrderDialog));
        });
        OpenEquipmentCommand = new RelayCommand(() => dialogs.ShowWindow(typeof(Work.Views.Windows.EquipmentCardWindow)));
    }

    public RelayCommand AssignTeamCommand { get; }
    public RelayCommand WriteOffCommand { get; }
    public RelayCommand CloseCommand { get; }
    public RelayCommand CancelCommand { get; }
    public RelayCommand OpenEquipmentCommand { get; }
}
