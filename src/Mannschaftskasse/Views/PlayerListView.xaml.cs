using Mannschaftskasse.Services;
using Mannschaftskasse.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Mannschaftskasse.Views;

public partial class PlayerListView : UserControl
{
    public PlayerListView()
    {
        InitializeComponent();
    }

    private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is DataGrid grid && grid.SelectedItem is PlayerSummary player)
        {
            var mainVm = Application.Current.MainWindow?.DataContext as MainViewModel;
            mainVm?.NavigateToPlayerDetailCommand.Execute(player.PlayerId);
        }
    }

    private void InactiveDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is DataGrid grid && grid.SelectedItem is PlayerSummary player)
        {
            var mainVm = Application.Current.MainWindow?.DataContext as MainViewModel;
            mainVm?.NavigateToPlayerDetailCommand.Execute(player.PlayerId);
        }
    }
}
