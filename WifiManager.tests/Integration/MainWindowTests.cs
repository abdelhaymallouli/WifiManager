using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using WifiManager.tests.TestDoubles;
using WifiManager.Models;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;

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

     

    [WpfFact]
    public async Task Refresh_Button_Replaces_Displayed_Networks()
    {
        _scanner.SetNetworks("Home");
        await OpenWindowAsync();
        _scanner.SetNetworks(new WifiNetwork("Office", 72, NetworkSecurity.Secured));

        await ClickRefreshAsync();

        Assert.Equal(2, _scanner.ScanCount);
        var list = Control<ListBox>("AvailableNetworksListBox");
        Assert.Single(list.Items);
        var text = VisibleText(list).ToList();
        Assert.Contains("Office", text);
        Assert.Contains("72%", text);
        Assert.Contains("Secured", text);
    }

    [WpfFact]
    public async Task Refresh_Button_is_Disabled_during_Startup_Scan()
    {
        _scanner.DelayCompletion();
        await OpenWindowAsync();
        try
        {
            Assert.False(RefreshButton.IsEnabled);
        }
        finally
        {
            _scanner.CompleteScan();
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
        }
    }

    [WpfFact]
    public async Task Refresh_Shows_Progress_and_Keeps_Previous_Results_Until_Completion()
    {
        _scanner.SetNetworks("Home");
        await OpenWindowAsync();
        _scanner.DelayCompletion();

        await ClickRefreshAsync();
        try
        {
            Assert.False(RefreshButton.IsEnabled);
            Assert.True(Control<ProgressBar>("ScanningProgressBar").IsVisible);
            Assert.Contains("Home", VisibleText(Control<ListBox>("AvailableNetworksListBox")));
        }
        finally
        {
            _scanner.CompleteScan();
            await Dispatcher.Yield(DispatcherPriority.ContextIdle);
        }

        Assert.True(RefreshButton.IsEnabled);
    }

    [WpfFact]
    public async Task Failed_Refresh_Allows_Retry()
    {
        _scanner.SetNetworks("Home");
        await OpenWindowAsync();
        _scanner.ExceptionToThrow = new Exception("Scan failed");

        await ClickRefreshAsync();

        Assert.Empty(Control<ListBox>("AvailableNetworksListBox").Items);
        Assert.Equal("Unable to scan for networks", Control<TextBlock>("StatusMessageTextBlock").Text);
        Assert.True(RefreshButton.IsEnabled);
        _scanner.ExceptionToThrow = null;
        await ClickRefreshAsync();
        Assert.Contains("Home", VisibleText(Control<ListBox>("AvailableNetworksListBox")));
        Assert.Empty(Control<TextBlock>("StatusMessageTextBlock").Text);
    }

    [WpfFact]
    public async Task Selecting_a_Secured_Network_Shows_a_Masked_Password_Field()
    {
        _scanner.SetNetworks(new WifiNetwork("Home", 81, NetworkSecurity.Secured),
            new WifiNetwork("Cafe", 80, NetworkSecurity.Open));
        await OpenWindowAsync();
        var list = Control<ListBox>("AvailableNetworksListBox");
        Assert.False(Control<Button>("ConnectButton").IsEnabled);
        list.SelectedIndex = 0;
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
        var password = Control<PasswordBox>("NetworkPassword");
        Assert.True(password.IsVisible);
        password.Password = "test-only";
        list.SelectedIndex = 1;
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
        Assert.False(password.IsVisible);
        Assert.Empty(password.Password);
    }
    private Button RefreshButton => Control<Button>("RefreshButton");

    private async Task ClickRefreshAsync()
    {
        var button = RefreshButton;
        Assert.True(button.IsVisible);
        Assert.Equal("Refresh", button.Content);
        var peer = new ButtonAutomationPeer(button);
        var invoke = Assert.IsAssignableFrom<IInvokeProvider>(peer.GetPattern(PatternInterface.Invoke));
        invoke.Invoke();
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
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
