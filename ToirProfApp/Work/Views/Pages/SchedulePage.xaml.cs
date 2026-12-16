using System.Windows.Controls;
using Work.ViewModels;

namespace Work.Views.Pages;

public partial class SchedulePage : Page
{
    public SchedulePage(SchedulePageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
