using WifiManager.Models;

namespace WifiManager.Services;

public interface IWifiConnection
{
    Task<WifiNetwork?> CurrentAsync();
    Task ConnectAsync(WifiNetwork network, string password);
    Task DisconnectAsync(WifiNetwork network);
}

public sealed class WifiOperationException(string message) : Exception(message);
