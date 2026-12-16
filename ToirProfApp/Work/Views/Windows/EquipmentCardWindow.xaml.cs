using System.Windows;
using Work.ViewModels;

namespace Work.Views.Windows;

public partial class EquipmentCardWindow : Window
{
    public EquipmentCardWindow(EquipmentCardWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
