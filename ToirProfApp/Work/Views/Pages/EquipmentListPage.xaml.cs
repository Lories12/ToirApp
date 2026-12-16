using System.Windows.Controls;
using Work.ViewModels;

namespace Work.Views.Pages;

public partial class EquipmentListPage : Page
{
    public EquipmentListPage(EquipmentListPageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
