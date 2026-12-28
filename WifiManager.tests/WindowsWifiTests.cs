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
}
