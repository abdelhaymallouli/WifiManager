namespace WifiManager.Models;

public sealed record WifiNetwork(
    string Name,
    int? SignalStrength = null,
    NetworkSecurity Security = NetworkSecurity.Unknown)
{
    public Guid AdapterId { get; init; }
    public string? ProfileName { get; init; }
    public string? SsidHex { get; init; }


    public string DisplayName => 
        string.IsNullOrEmpty(Name) ? "Hidden Network" : Name;
}
