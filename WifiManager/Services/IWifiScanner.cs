using WifiManager.Models;

namespace WifiManager.Services;

public interface IWifiScanner
{
    Task<IReadOnlyList<WifiNetwork>> ScanAsync();
}
