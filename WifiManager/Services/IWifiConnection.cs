using WifiManager.Models;

namespace WifiManager.Services;

public interface IWifiConnection
{
    Task<WifiNetwork?> CurrentAsync();
    Task ConnectAsync(WifiNetwork network, string password);
}

public sealed class WifiOperationException(string message) : Exception(message);
