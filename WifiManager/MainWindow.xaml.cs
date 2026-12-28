using System.Windows;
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
    }

    private async void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnWindowLoaded;
        await _model.RefreshNetworksAsync();
    }


    private void CancelSelection(object sender, RoutedEventArgs e)
    {
        _model.SelectedNetwork = null;
    }

}
