using System.Windows.Controls;
using Work.ViewModels;

namespace Work.Views.Pages;

public partial class MaterialsPage : Page
{
    public MaterialsPage(MaterialsPageViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
