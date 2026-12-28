using WifiManager.Models;
using WifiManager.tests.TestDoubles;
using WifiManager.ViewModels;

namespace WifiManager.tests;

public class MainWindowViewModelTests
{
    private readonly SpyWifiScanner _scanner = new();
    private readonly MainWindowViewModel _viewModel;

    public MainWindowViewModelTests()
    {
        _viewModel = new MainWindowViewModel(_scanner);
    }

    [Fact]
    public void Available_Networks_are_Initially_Empty()
    {
        Assert.Empty(_viewModel.AvailableNetworks);
    }

    [Fact]
    public async Task Duplicate_Networks_Appear_Only_Once()
    {
        _scanner.SetNetworks("Home", "Home", "home");

        await _viewModel.RefreshNetworksAsync();

        var names = _viewModel.AvailableNetworks.Select(network => network.Name);
        Assert.Equal(new[] { "Home", "home" }, names.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task New_Scan_Replaces_Previous_Networks()
    {
        _scanner.SetNetworks("Home", "Office");

        await _viewModel.RefreshNetworksAsync();

        _scanner.SetNetworks("Home");

        await _viewModel.RefreshNetworksAsync();

        var network = Assert.Single(_viewModel.AvailableNetworks);

        Assert.Equal("Home", network.Name);
    }

    [Fact]
    public async Task Refresh_Updates_Network_Signal_Strength()
    {
        _scanner.SetNetworks(new WifiNetwork("Home", 80));
        await _viewModel.RefreshNetworksAsync();

        _scanner.SetNetworks(new WifiNetwork("Home", 45));
        await _viewModel.RefreshNetworksAsync();

        var network = Assert.Single(_viewModel.AvailableNetworks);

        Assert.Equal(45, network.SignalStrength);
    }

    [Fact]
    public async Task Refresh_is_Ignored_While_Scanning()
    {
        _scanner.DelayCompletion();

        var firstScan = _viewModel.RefreshNetworksAsync();
        var secondScan = _viewModel.RefreshNetworksAsync();


        _scanner.CompleteScan();
        await Task.WhenAll(firstScan, secondScan);

        Assert.Equal(1, _scanner.ScanCount);
    }

    [Fact]
    public async Task Failed_Refreach_Clears_Previous_Networks()
    {
        _scanner.SetNetworks("Home", "Office");
        await _viewModel.RefreshNetworksAsync();

        _scanner.ExceptionToThrow = new Exception("Scan Failed");

        await _viewModel.RefreshNetworksAsync();

        Assert.Empty(_viewModel.AvailableNetworks);
    }

    [Fact]
    public async Task Previous_Networks_Remain_Visible_during_Refresh()
    {
        _scanner.SetNetworks("Home", "Office");
        await _viewModel.RefreshNetworksAsync();

        _scanner.SetNetworks("Cafe");
        _scanner.DelayCompletion();

        var refresh = _viewModel.RefreshNetworksAsync();

        try
        {
            var names = _viewModel.AvailableNetworks
                .Select(network => network.Name);

            Assert.Equal(new[] { "Home", "Office" }, names);
        }
        finally
        {
            _scanner.CompleteScan();
            await refresh;
        }
    }

    [Fact]
    public async Task Refresh_Clears_the_Previous_Error_Message()
    {
        _scanner.ExceptionToThrow = new Exception("Scan failed");
        await _viewModel.RefreshNetworksAsync();

        _scanner.ExceptionToThrow = null;
        _scanner.DelayCompletion();

        var refresh = _viewModel.RefreshNetworksAsync();

        try
        {
            Assert.Empty(_viewModel.StatusMessage);
        }
        finally
        {
            _scanner.CompleteScan();
            await refresh;
        }
    }

    [Fact]
    public async Task Refresh_Recovers_after_a_Previous_Failure()
    {
        _scanner.ExceptionToThrow = new Exception("Scan failed");
        await _viewModel.RefreshNetworksAsync();

        _scanner.ExceptionToThrow = null;
        _scanner.SetNetworks("Home", "Office");

        await _viewModel.RefreshNetworksAsync();

        var names = _viewModel.AvailableNetworks
            .Select(network => network.Name);

        Assert.Equal(new[] { "Home", "Office" }, names);
    }

    [Fact]
    public async Task Refresh_Updates_Network_Security()
    {
        _scanner.SetNetworks(new WifiNetwork("Home", Security: NetworkSecurity.Open));
        await _viewModel.RefreshNetworksAsync();

        _scanner.SetNetworks(new WifiNetwork("Home", Security: NetworkSecurity.Secured));
        await _viewModel.RefreshNetworksAsync();

        Assert.Equal(NetworkSecurity.Secured, Assert.Single(_viewModel.AvailableNetworks).Security);
    }

    [Fact]
    public void Executing_Refresh_Command_Requests_a_Scan()
    {
        _viewModel.RefreshCommand.Execute(null);

        Assert.Equal(1, _scanner.ScanCount);
    }
}
