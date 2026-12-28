using System.Xml.Linq;
using ManagedNativeWifi;
using WifiManager.Services;
using WifiManager.tests.TestDoubles;
using WifiManager.ViewModels;

namespace WifiManager.tests;

public class WindowsWifiTests
{
    [Fact]
    public void Missing_Adapter_and_Disabled_Radio_Have_Distinct_Messages()
    {
        var missing = Assert.Throws<WifiOperationException>(() => WindowsWifiScanner.EnsureRadioAvailable([]));
        var disabled = Assert.Throws<WifiOperationException>(() => WindowsWifiScanner.EnsureRadioAvailable([false]));
        Assert.Contains("adapter", missing.Message);
        Assert.Contains("disabled", disabled.Message);
        WindowsWifiScanner.EnsureRadioAvailable([false, true]);
    }

    [Fact]
    public async Task Permission_Failure_Explains_How_to_Restore_Access()
    {
        var scanner = new SpyWifiScanner { ExceptionToThrow = new UnauthorizedAccessException() };
        var model = new MainWindowViewModel(scanner);
        await model.RefreshNetworksAsync();
        Assert.Contains("permissions", model.StatusMessage);
    }

    [Theory]
    [InlineData(AuthenticationAlgorithm.RSNA_PSK, "WPA2PSK")]
    [InlineData(AuthenticationAlgorithm.WPA3_SAE, "WPA3SAE")]
    public void Personal_Profile_Preserves_Special_Characters(AuthenticationAlgorithm algorithm, string expected)
    {
        var profile = XDocument.Parse(TemporaryWifiProfile.Create(Network(algorithm), "test<&>123"));
        XNamespace ns = "http://www.microsoft.com/networking/WLAN/profile/v1";
        Assert.Equal(expected, profile.Descendants(ns + "authentication").Single().Value);
        Assert.Equal("test<&>123", profile.Descendants(ns + "keyMaterial").Single().Value);
        Assert.Equal("486F6D65", profile.Descendants(ns + "hex").Single().Value);
    }

    [Fact]
    public void Open_Profile_Has_No_Shared_Key()
    {
        var xml = TemporaryWifiProfile.Create(Network(AuthenticationAlgorithm.Open), "ignored");
        Assert.DoesNotContain("sharedKey", xml);
        Assert.DoesNotContain("ignored", xml);
    }

    [Fact]
    public void Enterprise_Networks_Never_Fall_Back_to_Open()
    {
        Assert.Throws<WifiOperationException>(() =>
            TemporaryWifiProfile.Create(Network(AuthenticationAlgorithm.RSNA), "test-only"));
    }

    private static AvailableNetworkInfo Network(AuthenticationAlgorithm algorithm) =>
        new(new NetworkIdentifier("Home"), BssType.Infrastructure, true, 90,
            algorithm != AuthenticationAlgorithm.Open, string.Empty, algorithm,
            algorithm == AuthenticationAlgorithm.Open ? CipherAlgorithm.None : CipherAlgorithm.CCMP);
}
