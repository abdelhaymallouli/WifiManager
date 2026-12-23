namespace WifiManager.Models;

public sealed record WifiNetwork(string Name, int? SignalStrength = null)
{
    public string DisplayName => string.IsNullOrEmpty(Name) ? "Hidden Network" : Name;
}
