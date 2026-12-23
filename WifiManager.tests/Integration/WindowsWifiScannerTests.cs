using WifiManager.Services;

namespace WifiManager.tests.Integration;

public class WindowsWifiScannerTests
{
    [Fact]
    [Trait("Category", "Integration")]
    public async Task Scan_Returns_Networks_with_Usable_Display_Names()
    {
        var networks = await new WindowsWifiScanner().ScanAsync();

        Assert.All(networks, network => Assert.NotEmpty(network.DisplayName));

        // A successful scan can be empty. Set a known SSID for a controlled hardware check.
        var expected = Environment.GetEnvironmentVariable("WIFIMANAGER_EXPECTED_SSID");
        if (!string.IsNullOrEmpty(expected))
            Assert.Contains(networks, network => network.Name == expected);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task Discovered_Networks_Provide_Signal_Strength()
    {
        var scanner = new WindowsWifiScanner();

        var networks = await scanner.ScanAsync();

        Assert.NotEmpty(networks);

        Assert.All(networks, network =>
        {
            Assert.NotNull(network.SignalStrength);
            Assert.InRange(network.SignalStrength.Value, 0, 100);
        });
    }
}
