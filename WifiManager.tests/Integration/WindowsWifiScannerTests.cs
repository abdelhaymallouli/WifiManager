using WifiManager.Services;

namespace WifiManager.tests.Integration;

public class WindowsWifiScannerTests
{

    [Fact]
    [Trait("Category", "Integration")]
    public async Task ShouldReturnNetworkList_WhenScanningWindowsWifi()
    {
        var scanner = new WindowsWifiScanner();

        var networks = await scanner.ScanAsync();


        Assert.NotNull(networks);
    }

}