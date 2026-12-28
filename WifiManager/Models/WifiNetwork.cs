namespace WifiManager.Models;

public sealed record WifiNetwork(
    string Name,
    int? SignalStrength = null,
    NetworkSecurity Security = NetworkSecurity.Unknown)
{
    public Guid AdapterId { get; init; }
    public string? ProfileName { get; init; }
    public string? SsidHex { get; init; }
    public bool NeedsPassword => Security == NetworkSecurity.Secured && string.IsNullOrEmpty(ProfileName);

    public bool Matches(WifiNetwork? other) => other != null &&
        Name == other.Name && Security == other.Security &&
        (SsidHex == null || other.SsidHex == null || SsidHex == other.SsidHex);

    public string DisplayName => 
        string.IsNullOrEmpty(Name) ? "Hidden Network" : Name;
}
