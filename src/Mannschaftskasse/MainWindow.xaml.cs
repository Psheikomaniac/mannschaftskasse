using Mannschaftskasse.ViewModels;
using System.Windows;

namespace Mannschaftskasse;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
