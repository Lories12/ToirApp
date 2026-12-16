using Work.Infrastructure;
using Work.Services;

namespace Work.ViewModels;

public sealed class EquipmentCardWindowViewModel : ObservableObject
{
    public EquipmentCardWindowViewModel(IDialogService dialogs)
    {
        EditCommand = new RelayCommand(() => dialogs.ShowDialog(typeof(Work.Views.Dialogs.EquipmentEditDialog)));
        ChangeStatusCommand = new RelayCommand(() => dialogs.ShowDialog(typeof(Work.Views.Dialogs.ChangeStatusDialog)));
        CreateWorkOrderCommand = new RelayCommand(() => dialogs.ShowDialog(typeof(Work.Views.Dialogs.WorkOrderCreateDialog)));
    }

    public RelayCommand EditCommand { get; }
    public RelayCommand ChangeStatusCommand { get; }
    public RelayCommand CreateWorkOrderCommand { get; }
}
