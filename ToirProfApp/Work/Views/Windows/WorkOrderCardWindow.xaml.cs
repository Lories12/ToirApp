using System.Windows;
using Work.ViewModels;

namespace Work.Views.Windows;

public partial class WorkOrderCardWindow : Window
{
    public WorkOrderCardWindow(WorkOrderCardWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
