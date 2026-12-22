using ManagedNativeWifi;

namespace WifiManager.Services;

public class WindowsWifiScanner : IWifiScanner
{
    public async Task<List<string>> ScanAsync()
    {
        var scannedInterfaceIds = await NativeWifi.ScanNetworksAsync(TimeSpan.FromSeconds(10));

        if(!scannedInterfaceIds.Any())
        {
            throw new InvalidOperationException(
                "No wifi Adapter Completed the scan");
        }

        return NativeWifi.EnumerateAvailableNetworkSsids()
            .Select(ssid => ssid.ToString())
            .ToList();
    }
}
