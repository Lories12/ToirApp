using Work.Infrastructure;

namespace Work.ViewModels;

public sealed class ChangeStatusDialogViewModel : ObservableObject
{
    public RelayCommand ConfirmCommand { get; }

    public ChangeStatusDialogViewModel()
    {
        ConfirmCommand = new RelayCommand(() => { });
    }
}
