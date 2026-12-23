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
    public void Network_List_is_Initially_Empty()
    {
        Assert.Empty(_viewModel.AvailableNetworks);
    }

    [Fact]
    public async Task Duplicate_Networks_Appear_Only_Once()
    {
        _scanner.SetNetworks("Home", "Home", "home");

        await _viewModel.InitializeAsync();

        var names = _viewModel.AvailableNetworks.Select(network => network.Name);
        Assert.Equal(new[] { "Home", "home" }, names.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Hidden_Networks_Display_a_Default_Name()
    {
        _scanner.SetNetworks("");

        await _viewModel.InitializeAsync();

        var network = Assert.Single(_viewModel.AvailableNetworks);
        Assert.Equal("Hidden Network", network.DisplayName);
    }

    [Fact]
    public async Task New_Scan_Replaces_Previous_Networks()
    {
        _scanner.SetNetworks("Home", "Office");

        await _viewModel.InitializeAsync();

        _scanner.SetNetworks("Home");

        await _viewModel.InitializeAsync();

        var network = Assert.Single(_viewModel.AvailableNetworks);

        Assert.Equal("Home", network.Name);
    }
}
