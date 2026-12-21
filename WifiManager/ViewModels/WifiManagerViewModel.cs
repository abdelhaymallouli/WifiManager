

namespace WifiManager.ViewModels;

public class WifiManagerViewModel
{
    public string WifiTitle { get; set; } = "Wifi List";

    public List<string> WifiList { get; } = new();
}
