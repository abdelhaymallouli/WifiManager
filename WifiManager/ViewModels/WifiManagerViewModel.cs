using WifiManager.Services;

namespace WifiManager.ViewModels;


public class WifiManagerViewModel
{
    public string WifiListTitle { get; } = "Wifi List";

    public List<string> WifiList { get; } = new();



    private readonly IWifiScanner _wifiScanner;

    public WifiManagerViewModel(IWifiScanner wifiScanner)
    {
        _wifiScanner = wifiScanner;
    }

    public void Initialize()
    {
        WifiList.AddRange(_wifiScanner.Scan().Distinct());
    }
}
