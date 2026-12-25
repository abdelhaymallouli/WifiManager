using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using WifiManager.tests.TestDoubles;
using WifiManager.Models;
using System.Formats.Asn1;

namespace WifiManager.tests.Integration;

[Trait("Category", "Integration")]
public class MainWindowTests : IDisposable
{
    private readonly SpyWifiScanner _scanner = new();
    private readonly MainWindow _window;

    public MainWindowTests()
    {
        _window = new MainWindow(_scanner);
    }

    [WpfFact]
    public async Task Opening_the_Window_Starts_a_Scan()
    {
        await OpenWindowAsync();

        Assert.True(_scanner.ScanWasCalled);
    }

    [WpfFact]
    public async Task Discovered_Networks_Are_Displayed()
    {
        _scanner.SetNetworks("Café 5G", "Office");
        _scanner.DelayCompletion();
        await OpenWindowAsync();

        _scanner.CompleteScan();
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);

        var list = Control<ListBox>("AvailableNetworksListBox");
        var visibleText = VisibleText(list).ToList();

        Assert.Equal(2, list.Items.Count);
        Assert.Contains("Café 5G", visibleText);
        Assert.Contains("Office", visibleText);
    }

    [WpfFact]
    public async Task Empty_Scan_Displays_No_Networks_Found()
    {
        await OpenWindowAsync();

        Assert.Equal("No networks found", Control<TextBlock>("StatusMessageTextBlock").Text);
    }

    [WpfFact]
    public async Task Loading_Indicator_is_Visible_during_Scanning()
    {
        _scanner.DelayCompletion();

        await OpenWindowAsync();

        Assert.True(Control<ProgressBar>("ScanningProgressBar").IsVisible);
    }

    [WpfTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Loading_Indicator_Disappears_after_Scanning(bool scanFails)
    {
        if (scanFails)
            _scanner.ExceptionToThrow = new Exception("Scan failed");

        await OpenWindowAsync();

        Assert.False(Control<ProgressBar>("ScanningProgressBar").IsVisible);
    }

    [WpfFact]
    public async Task Failed_Scan_Displays_an_Error_Message()
    {
        _scanner.ExceptionToThrow = new Exception("Scan failed");

        await OpenWindowAsync();

        Assert.Equal("Unable to scan for networks", Control<TextBlock>("StatusMessageTextBlock").Text);
    }

    [WpfFact]
    public async Task Network_Displays_its_Signal_Strength_as_a_Percentage()
    {
        _scanner.SetNetworks(new WifiNetwork("Home", 80));

        await OpenWindowAsync();

        var list = Control<ListBox>("AvailableNetworksListBox");

        Assert.Contains("80%", VisibleText(list));
    }

    [WpfTheory]
    [InlineData(NetworkSecurity.Secured, "Secured")]
    [InlineData(NetworkSecurity.Open, "Open")]
    [InlineData(NetworkSecurity.Unknown, "Unknown")]
    public async Task Network_Displays_its_Security_Status(
        NetworkSecurity security, string expectedStatus)
    {
        _scanner.SetNetworks(new WifiNetwork("Home", Security: security));

        await OpenWindowAsync();

        var list = Control<ListBox>("AvailableNetworksListBox");

        Assert.Contains(expectedStatus, VisibleText(list));
    }

     

    private async Task OpenWindowAsync()
    {
        _window.Show();
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
    }



    private T Control<T>(string name) => Assert.IsType<T>(_window.FindName(name));

    public void Dispose() => _window.Close();

    private static IEnumerable<string> VisibleText(DependencyObject parent)
    {
        if (parent is TextBlock { IsVisible: true } text)
            yield return text.Text;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            foreach (var value in VisibleText(VisualTreeHelper.GetChild(parent, i)))
                yield return value;
        }
    }

}
