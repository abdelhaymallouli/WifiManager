using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using WifiManager.Commands;
using WifiManager.Models;
using WifiManager.Services;

namespace WifiManager.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly IWifiScanner _wifiScanner;
    private readonly IWifiConnection? _connection;
    private WifiNetwork? _selected;
    private WifiNetwork? _connected;
    private string _message = string.Empty;
    private string? _operation;
    private bool _scanning;
    private bool _checking;
    private bool _statusUnknown;
    private int _revision;

    public MainWindowViewModel(IWifiScanner wifiScanner, IWifiConnection? connection = null)
    {
        _wifiScanner = wifiScanner;
        _connection = connection;
        _statusUnknown = connection != null;
        RefreshCommand = new AsyncRelayCommand(RefreshNetworksAsync, () => !IsBusy);
    }

    public string Title => "Wifi List";
    public ObservableCollection<WifiNetwork> AvailableNetworks { get; } = new();
    public AsyncRelayCommand RefreshCommand { get; }
    public bool IsScanning => _scanning;
    public bool IsBusy => IsScanning || _operation != null;
    public bool CanSelect => !IsBusy;
    public bool RequiresPassword => SelectedNetwork?.NeedsPassword == true;
    public bool CanConnect => !IsBusy && _connection != null &&
        SelectedNetwork is { Security: not NetworkSecurity.Unknown } target &&
        !target.Matches(ConnectedNetwork);
    public WifiNetwork? ConnectedNetwork => _connected;
    public string ConnectionStatus => _operation ?? (_statusUnknown ? "Connection status unavailable" :
        _connected == null ? "Disconnected" : $"Connected to {_connected.DisplayName}");

    public WifiNetwork? SelectedNetwork
    {
        get => _selected;
        set
        {
            if (!SetProperty(ref _selected, value)) return;
            Notify(nameof(RequiresPassword));
            Notify(nameof(CanConnect));
        }
    }

    public string StatusMessage
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public async Task RefreshNetworksAsync()
    {
        if (IsBusy) return;
        _scanning = true;
        Notify(nameof(IsScanning));
        UpdateActions();
        StatusMessage = string.Empty;
        try
        {
            var results = await _wifiScanner.ScanAsync();
            var selection = SelectedNetwork;
            AvailableNetworks.Clear();
            foreach (var network in results.DistinctBy(n => (n.Name, n.Security)))
                AvailableNetworks.Add(network);

            SelectedNetwork = selection == null ? null : AvailableNetworks.FirstOrDefault(selection.Matches);
            if (AvailableNetworks.Count == 0)
                StatusMessage = "No networks found";
        }
        catch (Exception error)
        {
            SelectedNetwork = null;
            AvailableNetworks.Clear();
            StatusMessage = FailureMessage(error, "Unable to scan for networks");
        }
        finally
        {
            _scanning = false;
            Notify(nameof(IsScanning));
            UpdateActions();
        }
    }

    public Task ConnectAsync(string password)
    {
        if (!CanConnect || SelectedNetwork is not { } target) return Task.CompletedTask;
        if (target.NeedsPassword && string.IsNullOrEmpty(password))
        {
            StatusMessage = "Enter the network password.";
            return Task.CompletedTask;
        }
        return ChangeConnectionAsync(target, target.NeedsPassword ? password : string.Empty);
    }

    private async Task ChangeConnectionAsync(WifiNetwork target, string password)
    {
        _revision++;
        _operation = $"Connecting to {target.DisplayName}…";
        StatusMessage = string.Empty;
        UpdateActions();
        try
        {
            await _connection!.ConnectAsync(target, password);
        }
        catch (Exception error)
        {
            StatusMessage = FailureMessage(error, "Connection failed. Check the password and network availability.");
        }
        finally
        {
            await ReadConnectionAsync();
            _operation = null;
            UpdateActions();
        }

        if (StatusMessage.Length == 0 && (_statusUnknown || !target.Matches(_connected)))
            StatusMessage = "Windows did not confirm the connection.";
    }

    public async Task UpdateConnectionAsync()
    {
        if (_connection == null || _checking || _operation != null) return;
        _checking = true;
        try { await ReadConnectionAsync(); }
        finally { _checking = false; }
    }

    private async Task ReadConnectionAsync()
    {
        var revision = _revision;
        WifiNetwork? current;
        bool unknown;
        try
        {
            current = await _connection!.CurrentAsync();
            unknown = false;
        }
        catch (Exception)
        {
            current = null;
            unknown = true;
        }
        if (revision != _revision || (current == _connected && unknown == _statusUnknown)) return;
        _statusUnknown = unknown;
        _connected = current;
        Notify(nameof(ConnectedNetwork));
        UpdateActions();
    }

    private static string FailureMessage(Exception error, string fallback) => error switch
    {
        WifiOperationException => error.Message,
        UnauthorizedAccessException => "Wi-Fi access denied. Check Windows location permissions.",
        TimeoutException => "The Wi-Fi request timed out. Try again.",
        _ => fallback
    };

    private void UpdateActions()
    {
        Notify(nameof(ConnectionStatus));
        Notify(nameof(IsBusy));
        Notify(nameof(CanSelect));
        Notify(nameof(CanConnect));
        RefreshCommand.NotifyCanExecuteChanged();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        Notify(name);
        return true;
    }

    private void Notify(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
