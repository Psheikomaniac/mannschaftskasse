using Mannschaftskasse.Services;
using Mannschaftskasse.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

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

    private void InactiveDataGrid_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not DataGrid grid) return;
        var row = FindVisualParent<DataGridRow>(e.OriginalSource as DependencyObject);
        if (row is not null) row.IsSelected = true;
    }

    private void DataGrid_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not DataGrid grid) return;
        var row = FindVisualParent<DataGridRow>(e.OriginalSource as DependencyObject);
        if (row is not null) row.IsSelected = true;
    }

    private static T? FindVisualParent<T>(DependencyObject? child) where T : DependencyObject
    {
        while (child is not null)
        {
            if (child is T t) return t;
            child = VisualTreeHelper.GetParent(child);
        }
        return null;
    }
}
