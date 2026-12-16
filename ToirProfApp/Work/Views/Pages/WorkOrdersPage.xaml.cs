using System.Windows.Controls;
using Work.ViewModels;

namespace Work.Views.Pages;

public partial class WorkOrdersPage : Page
{
    public WorkOrdersPage(WorkOrdersPageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
