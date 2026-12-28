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
        DisconnectCommand = new AsyncRelayCommand(DisconnectAsync, () => CanDisconnect);
    }

    public string Title => "Wifi List";
    public ObservableCollection<WifiNetwork> AvailableNetworks { get; } = new();
    public AsyncRelayCommand RefreshCommand { get; }
    public AsyncRelayCommand DisconnectCommand { get; }
    public bool IsScanning => _scanning;
    public bool IsBusy => IsScanning || _operation != null;
    public bool CanSelect => !IsBusy;
    public bool RequiresPassword => SelectedNetwork?.NeedsPassword == true;
    public bool CanDisconnect => !IsBusy && ConnectedNetwork != null && !_statusUnknown;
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
        return ChangeConnectionAsync(target, true, target.NeedsPassword ? password : string.Empty);
    }

    public Task DisconnectAsync() => CanDisconnect && ConnectedNetwork is { } current
        ? ChangeConnectionAsync(current, false, string.Empty) : Task.CompletedTask;

    private async Task ChangeConnectionAsync(WifiNetwork target, bool connect, string password)
    {
        _revision++;
        _operation = connect ? $"Connecting to {target.DisplayName}…" : "Disconnecting…";
        StatusMessage = string.Empty;
        UpdateActions();
        try
        {
            if (connect)
                await _connection!.ConnectAsync(target, password);
            else
                await _connection!.DisconnectAsync(target);
        }
        catch (Exception error)
        {
            StatusMessage = FailureMessage(error, connect
                ? "Connection failed. Check the password and network availability."
                : "Unable to disconnect. Try again.");
        }
        finally
        {
            await ReadConnectionAsync();
            _operation = null;
            UpdateActions();
        }

        if (StatusMessage.Length == 0 && (_statusUnknown || target.Matches(_connected) != connect))
            StatusMessage = connect ? "Windows did not confirm the connection." : "Windows did not confirm disconnection.";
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
        Notify(nameof(CanDisconnect));
        RefreshCommand.NotifyCanExecuteChanged();
        DisconnectCommand.NotifyCanExecuteChanged();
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
