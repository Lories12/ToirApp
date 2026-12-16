using System.Windows.Controls;
using Work.ViewModels;

namespace Work.Views.Pages;

public partial class DashboardPage : Page
{
    public DashboardPage(DashboardPageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
