using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using WifiManager.Services;
using WifiManager.ViewModels;

namespace WifiManager;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _monitor = new() { Interval = TimeSpan.FromSeconds(3) };
    private readonly MainWindowViewModel _model;

    public MainWindow() : this(new WindowsWifiScanner(), new WindowsWifiConnection()) { }

    public MainWindow(IWifiScanner scanner, IWifiConnection? connection = null)
    {
        InitializeComponent();
        DataContext = _model = new MainWindowViewModel(scanner, connection);
        Loaded += OnWindowLoaded;
        if (connection != null)
        {
            _monitor.Tick += async (_, _) => await _model.UpdateConnectionAsync();
            _monitor.Start();
        }
        Closed += (_, _) =>
        {
            _monitor.Stop();
            NetworkPassword.Clear();
        };
    }

    private async void OnWindowLoaded(object sender, RoutedEventArgs e)
    {
        Loaded -= OnWindowLoaded;
        await Task.WhenAll(_model.UpdateConnectionAsync(), _model.RefreshNetworksAsync());
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) =>
        NetworkPassword?.Clear();

    private void CancelSelection(object sender, RoutedEventArgs e)
    {
        NetworkPassword.Clear();
        _model.SelectedNetwork = null;
    }

    private async void Connect(object sender, RoutedEventArgs e)
    {
        var password = NetworkPassword.Password;
        NetworkPassword.Clear();
        await _model.ConnectAsync(password);
    }
}
