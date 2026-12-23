using WifiManager.Services;

namespace WifiManager.tests.Integration;

public class WindowsWifiScannerTests
{

    [Fact]
    [Trait("Category", "Integration")]
    public async Task Scan_Returns_a_Non_Null_Network_List()
    {
        var scanner = new WindowsWifiScanner();

        var networks = await scanner.ScanAsync();


        Assert.NotNull(networks);
    }

}