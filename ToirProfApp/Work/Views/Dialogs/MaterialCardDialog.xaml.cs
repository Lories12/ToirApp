using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class MaterialCardDialog : Window
{
    public MaterialCardDialog(MaterialCardDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
