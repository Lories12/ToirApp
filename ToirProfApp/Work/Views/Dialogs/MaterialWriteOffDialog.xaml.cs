using System.Windows;
using Work.ViewModels;

namespace Work.Views.Dialogs;

public partial class MaterialWriteOffDialog : Window
{
    public MaterialWriteOffDialog(MaterialWriteOffDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
