namespace WifiManager.Models;

public sealed record WifiNetwork(
    string Name,
    int? SignalStrength = null,
   NetworkSecurity Security = NetworkSecurity.Unknown)
{
    public string DisplayName => 
        string.IsNullOrEmpty(Name) ? "Hidden Network" : Name;
}
