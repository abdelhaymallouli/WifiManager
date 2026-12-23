using WifiManager.Models;
using ManagedNativeWifi;

namespace WifiManager.Services;

public class WindowsWifiScanner : IWifiScanner
{
    public async Task<IReadOnlyList<WifiNetwork>> ScanAsync()
    {
        var scannedInterfaceIds = await NativeWifi.ScanNetworksAsync(TimeSpan.FromSeconds(10));

        if (!scannedInterfaceIds.Any())
        {
            throw new InvalidOperationException(
                "No wifi Adapter Completed the scan");
        }

        return NativeWifi.EnumerateAvailableNetworks()
            .Select(MaptoWifiNetwork)
            .ToList();
    }

    private static WifiNetwork MaptoWifiNetwork(AvailableNetworkInfo network)
    {
        return new WifiNetwork(network.Ssid.ToString() ?? string.Empty,
                network.SignalQuality);
    } 
} 
    