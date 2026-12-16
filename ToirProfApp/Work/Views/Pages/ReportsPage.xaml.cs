using System.Windows.Controls;
using Work.ViewModels;

namespace Work.Views.Pages;

public partial class ReportsPage : Page
{
    public ReportsPage(ReportsPageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
