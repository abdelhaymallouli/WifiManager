using WifiManager.ViewModels;
using System.Windows.Threading;
using System.Windows.Controls;
using WifiManager.tests.TestDoubles;

namespace WifiManager.tests.Integration;

public class MainWindowTests
{
    [WpfFact]
    [Trait("Category", "Integration")]
    public void Data_Context_is_a_Wifi_Manager_View_Model()
    {
        var window = new MainWindow();

        try
        {
            Assert.IsType<MainWindowViewModel>(window.DataContext);
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    [Trait("Category", "Integration")]
    public async Task Window_Title_Matches_Wifi_List_Title()
    {
        var window = new MainWindow();
        try
        {
            var viewModel = Assert.IsType<MainWindowViewModel>(window.DataContext);

            await Dispatcher.Yield(DispatcherPriority.ContextIdle);

            Assert.Equal(viewModel.Title, window.Title);
        }
        finally
        {
            window.Close();
        }
    }


    [WpfFact]
    [Trait("Category", "Integration")]
    public async Task Adding_a_Network_Updates_the_Displayed_List()
    {
        var window = new MainWindow();

        try
        {
            var viewModel = Assert.IsType<MainWindowViewModel>(window.DataContext);

            await Dispatcher.Yield(DispatcherPriority.ContextIdle);

            viewModel.AvailableNetworks.Add("Home_Wifi");

            await Dispatcher.Yield(DispatcherPriority.ContextIdle);

            var listBox = Assert.IsType<ListBox>(window.FindName("AvailableNetworksListBox"));

            Assert.Single(listBox.Items);
            Assert.Equal("Home_Wifi", listBox.Items[0]);
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    [Trait("Category", "Integration")]
    public async Task Opening_the_Window_Starts_a_Wifi_Scan()
    {
        var scanner = new SpyWifiScanner();
        var window = new MainWindow(scanner);

        try
        {
            window.Show();

            await Dispatcher.Yield(DispatcherPriority.ContextIdle);

            Assert.True(scanner.ScanWasCalled);
        }
        finally
        {
            window.Close();
        }

    }

    [WpfFact]
    [Trait("Category", "Integration")]
    public async Task Loading_Indicator_is_Visible_during_Scanning()
    {
        var scanner = new SpyWifiScanner();
        scanner.DelayCompletion();
        try
        {

            var isVisible = await IsLoadingIndicatorVisibleAsync(scanner);

            Assert.True(isVisible);
        }
        finally
        {
            scanner.CompleteScan();
        }
    }

    [WpfFact]
    [Trait("Category", "Integration")]
    public async Task Loading_Indicator_is_Hidden_after_Scanning()
    {
        var scanner = new SpyWifiScanner();

        var isVisible = await IsLoadingIndicatorVisibleAsync(scanner);

        Assert.False(isVisible);

    }

    [WpfFact]
    [Trait("Category", "Integration")]
    public async Task Loading_Indicator_is_Hidden_after_Scan_Failure()
    {
        var scanner = new SpyWifiScanner();
        scanner.ExceptionToThrow = new Exception("Scan Failed");

        var isVisible = await IsLoadingIndicatorVisibleAsync(scanner);

        Assert.False(isVisible);

    }


    private static async Task<bool> IsLoadingIndicatorVisibleAsync(SpyWifiScanner scanner)
    {
        var window = new MainWindow(scanner);
        try
        {
            window.Show();

            await Dispatcher.Yield(DispatcherPriority.ContextIdle);

            var progressBar = Assert.IsType<ProgressBar>(
                window.FindName("ScanningProgressBar"));

            Assert.True(scanner.ScanWasCalled);

            return progressBar.IsVisible;
        }
        finally
        {
            window.Close();
        }
    }
}
