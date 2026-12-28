using ManagedNativeWifi;
using WifiManager.Models;

namespace WifiManager.Services;

public sealed class WindowsWifiConnection : IWifiConnection
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(25);
    private Guid _preferredAdapter;

    public Task<WifiNetwork?> CurrentAsync() => Task.Run<WifiNetwork?>(() =>
    {
        var adapter = NativeWifi.EnumerateInterfaceConnections()
            .Where(item => item.IsConnected)
            .OrderByDescending(item => item.Id == _preferredAdapter)
            .FirstOrDefault();
        if (adapter == null) return null;

        var (_, current) = NativeWifi.GetCurrentConnection(adapter.Id);
        if (current == null) throw new WifiOperationException("Connection status unavailable.");
        return new WifiNetwork(current.Ssid.ToString() ?? string.Empty, current.SignalQuality,
            current.IsSecurityEnabled ? NetworkSecurity.Secured : NetworkSecurity.Open)
        {
            AdapterId = adapter.Id,
            SsidHex = Convert.ToHexString(current.Ssid.ToBytes()),
            ProfileName = current.ProfileName
        };
    });

    public Task ConnectAsync(WifiNetwork network, string password) => Task.Run(async () =>
    {
        var id = network.AdapterId;
        var match = WindowsWifiScanner.NetworksOn(id).FirstOrDefault(item =>
            WindowsWifiScanner.MapToWifiNetwork(id, item).Matches(network) &&
            item.ProfileName == network.ProfileName);
        if (match == null)
            throw new WifiOperationException("Network unavailable or changed. Refresh and select it again.");
        if (!match.IsConnectable)
            throw new WifiOperationException("Windows cannot connect to this network.");
        _preferredAdapter = id;
        if (!string.IsNullOrEmpty(match.ProfileName))
        {
            if (!await NativeWifi.ConnectNetworkAsync(id, match.ProfileName, match.BssType, Timeout))
                throw new WifiOperationException("Windows could not connect using the saved profile. Check it in Windows settings.");
            return;
        }

        var profile = TemporaryWifiProfile.Create(match, password);
        await TemporaryWifiProfile.ConnectAsync(id, Convert.ToHexString(match.Ssid.ToBytes()), profile, Timeout);
    });

    public Task DisconnectAsync(WifiNetwork network) => Task.Run(async () =>
    {
        var (_, active) = NativeWifi.GetCurrentConnection(network.AdapterId);
        if (active == null || Convert.ToHexString(active.Ssid.ToBytes()) != network.SsidHex ||
            active.ProfileName != network.ProfileName)
            throw new WifiOperationException("The active network changed. Check the current connection.");
        if (!await NativeWifi.DisconnectNetworkAsync(network.AdapterId, Timeout))
            throw new WifiOperationException("Windows could not disconnect. Try again.");
    });
}
