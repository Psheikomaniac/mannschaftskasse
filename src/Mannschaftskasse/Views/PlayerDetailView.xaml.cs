using Mannschaftskasse.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Mannschaftskasse.Views;

public partial class PlayerDetailView : UserControl
{
    public PlayerDetailView()
    {
        InitializeComponent();
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        var mainVm = Application.Current.MainWindow?.DataContext as MainViewModel;
        mainVm?.NavigateToPlayersCommand.Execute(null);
    }
}
