using System.Windows.Controls;
using Work.ViewModels;

namespace Work.Views.Pages;

public partial class TeamsPage : Page
{
    public TeamsPage(TeamsPageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
