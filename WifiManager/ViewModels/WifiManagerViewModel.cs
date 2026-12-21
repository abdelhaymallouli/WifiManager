using WifiManager.Services;

namespace WifiManager.ViewModels;


public class WifiManagerViewModel
{
    public string WifiListTitle { get; } = "Wifi List";

    public List<string> WifiList { get; } = new();
    public string StatusMessage { get; private set; } = string.Empty;

    public bool IsScanning { get; private set; }



    private readonly IWifiScanner _wifiScanner;

    public WifiManagerViewModel(IWifiScanner wifiScanner)
    {
        _wifiScanner = wifiScanner;
    }

    public async Task InitializeAsync()
    {
        try
        {
            IsScanning = true;
            var results = await _wifiScanner.ScanAsync();

            PopulateWifiList(results);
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

    private void PopulateWifiList(IEnumerable<string> networks)
    {
        WifiList.AddRange(networks
                .Distinct()
                .Select(GetDisplayName));

        if (WifiList.Count == 0)
        {
            StatusMessage = "No networks found";
        }
    }

    private static string GetDisplayName(string name)
    {
        return String.IsNullOrEmpty(name) ? "Hidden Network" : name;
    }
}
