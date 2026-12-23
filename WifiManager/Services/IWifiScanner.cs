
namespace WifiManager.Services;

public interface IWifiScanner
{
    Task<List<string>> ScanAsync();
}
