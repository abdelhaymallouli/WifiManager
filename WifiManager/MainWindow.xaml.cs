using System.Windows;
using System.Windows.Controls;
using WifiManager.Services;
using WifiManager.ViewModels;

namespace WifiManager;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _model;

    public MainWindow() : this(new WindowsWifiScanner()) { }

    public MainWindow(IWifiScanner scanner)
    {
        InitializeComponent();
        DataContext = _model = new MainWindowViewModel(scanner);
        Loaded += OnWindowLoaded;
        Closed += (_, _) =>
        {
            NetworkPassword.Clear();
        };
    }

    private async void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnWindowLoaded;
        await _model.RefreshNetworksAsync();
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) =>
        NetworkPassword?.Clear();

    private void CancelSelection(object sender, RoutedEventArgs e)
    {
        NetworkPassword.Clear();
        _model.SelectedNetwork = null;
    }

}
