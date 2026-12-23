using WifiManager.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;


namespace WifiManager.ViewModels;


public class MainWindowViewModel : INotifyPropertyChanged
{
    public string Title { get; } = "Wifi List";

    public ObservableCollection<string> AvailableNetworks { get; } = new();
    private string _statusMessage = string.Empty;
    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (_statusMessage == value)
                return;

            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    private bool _isScanning;
    public bool IsScanning
    {
        get => _isScanning;
        private set
        {
            if (_isScanning == value)
                return;

            _isScanning = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private readonly IWifiScanner _wifiScanner;

    public MainWindowViewModel(IWifiScanner wifiScanner)
    {
        _wifiScanner = wifiScanner;
    }

    public async Task InitializeAsync()
    {
        try
        {
            IsScanning = true;
            var discoveredNetworks = await _wifiScanner.ScanAsync();

            PopulateAvailableNetworks(discoveredNetworks);
        }
        catch (Exception)
        {
            StatusMessage = "Unable to scan for networks";
        }
        finally
        {
            IsScanning = false;
        }
    }

    private void PopulateAvailableNetworks(IEnumerable<string> networks)
    {
        var displayNames = networks
            .Distinct()
            .Select(GetNetworkDisplayName);

        foreach (var networkName in displayNames)
        {
            AvailableNetworks.Add(networkName);
        }


        if (AvailableNetworks.Count == 0)
        {
            StatusMessage = "No networks found";
        }
    }

    private static string GetNetworkDisplayName(string networkName)
    {
        return String.IsNullOrEmpty(networkName) ? "Hidden Network" : networkName;
    }

    private void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this,
           new PropertyChangedEventArgs(propertyName));
    }


}
