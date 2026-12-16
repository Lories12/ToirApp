using System.Windows;
using Work.ViewModels;

namespace Work.Views.Windows;

public partial class PhotoViewerWindow : Window
{
    public PhotoViewerWindow(PhotoViewerWindowViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
