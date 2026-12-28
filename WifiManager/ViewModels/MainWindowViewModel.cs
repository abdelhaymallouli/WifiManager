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
    private WifiNetwork? _selected;
    private string _message = string.Empty;
    private bool _scanning;

    public MainWindowViewModel(IWifiScanner wifiScanner)
    {
        _wifiScanner = wifiScanner;
        RefreshCommand = new AsyncRelayCommand(RefreshNetworksAsync, () => !IsBusy);
    }

    public string Title => "Wifi List";
    public ObservableCollection<WifiNetwork> AvailableNetworks { get; } = new();
    public AsyncRelayCommand RefreshCommand { get; }
    public bool IsScanning => _scanning;
    public bool IsBusy => IsScanning;
    public bool CanSelect => !IsBusy;
    public bool RequiresPassword => SelectedNetwork?.NeedsPassword == true;

    public WifiNetwork? SelectedNetwork
    {
        get => _selected;
        set
        {
            if (!SetProperty(ref _selected, value)) return;
            Notify(nameof(RequiresPassword));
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

    private static string FailureMessage(Exception error, string fallback) => error switch
    {
        WifiOperationException => error.Message,
        UnauthorizedAccessException => "Wi-Fi access denied. Check Windows location permissions.",
        TimeoutException => "The Wi-Fi request timed out. Try again.",
        _ => fallback
    };

    private void UpdateActions()
    {
        Notify(nameof(IsBusy));
        Notify(nameof(CanSelect));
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
