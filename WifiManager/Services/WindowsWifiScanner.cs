using ManagedNativeWifi;
using WifiManager.Models;

namespace WifiManager.Services;

public class WindowsWifiScanner : IWifiScanner
{
    public Task<IReadOnlyList<WifiNetwork>> ScanAsync() => Task.Run<IReadOnlyList<WifiNetwork>>(async () =>
    {
        var adapters = NativeWifi.EnumerateInterfaceConnections().ToArray();
        EnsureRadioAvailable(adapters.Select(adapter => adapter.IsRadioOn).ToArray());

        var ids = (await NativeWifi.ScanNetworksAsync(TimeSpan.FromSeconds(10))).ToArray();
        if (ids.Length == 0)
            throw new WifiOperationException("No adapter completed the scan. Try refreshing.");

        return ids.SelectMany(id => NetworksOn(id)
            .Select(info => MapToWifiNetwork(id, info))).ToList();
    });

    internal static void EnsureRadioAvailable(bool[] radios)
    {
        if (radios.Length == 0)
            throw new WifiOperationException("No Wi-Fi adapter found.");
        if (!radios.Any(on => on))
            throw new WifiOperationException("Wi-Fi is disabled. Turn it on and refresh.");
    }

    internal static IEnumerable<AvailableNetworkInfo> NetworksOn(Guid id)
    {
        var (result, networks) = NativeWifi.EnumerateAvailableNetworks(id);
        if (result != ActionResult.Success)
            throw new WifiOperationException("Unable to read available networks. Try refreshing.");
        return networks;
    }

    internal static WifiNetwork MapToWifiNetwork(Guid id, AvailableNetworkInfo info) =>
        new(info.Ssid.ToString() ?? string.Empty, info.SignalQuality,
            info.IsSecurityEnabled ? NetworkSecurity.Secured : NetworkSecurity.Open)
        {
            AdapterId = id,
            SsidHex = Convert.ToHexString(info.Ssid.ToBytes()),
            ProfileName = info.ProfileName
        };
}
