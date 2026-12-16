using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class MaterialOrderRequestDialog : Window
{
    public MaterialOrderRequestDialog(MaterialOrderRequestDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
