using System.Windows;
using Work.ViewModels;

namespace Work.Views.Windows;

public partial class ReportPreviewWindow : Window
{
    public ReportPreviewWindow(ReportPreviewWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
