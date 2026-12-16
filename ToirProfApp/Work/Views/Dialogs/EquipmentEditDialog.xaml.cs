using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class EquipmentEditDialog : Window
{
    public EquipmentEditDialog(EquipmentEditDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
