using WifiManager.Models;
using WifiManager.Services;
using WifiManager.tests.TestDoubles;
using WifiManager.ViewModels;

namespace WifiManager.tests;

public class ConnectionTests
{
    private readonly SpyWifiScanner _scanner = new();
    private readonly MainWindowViewModel _model;
    private readonly WifiNetwork _home = new("Home", 81, NetworkSecurity.Secured);

    public ConnectionTests()
    {
        _model = new MainWindowViewModel(_scanner);
    }

    [Fact]
    public async Task Selection_Survives_Signal_Changes_but_Not_a_Missing_Network()
    {
        _scanner.SetNetworks(_home, _home with { Security = NetworkSecurity.Open });
        await _model.RefreshNetworksAsync();
        Assert.Equal(2, _model.AvailableNetworks.Count);
        _model.SelectedNetwork = _home;

        _scanner.SetNetworks(_home with { SignalStrength = 35 });
        await _model.RefreshNetworksAsync();
        Assert.Equal(35, _model.SelectedNetwork?.SignalStrength);

        _scanner.SetNetworks("Other");
        await _model.RefreshNetworksAsync();
        Assert.Null(_model.SelectedNetwork);
    }
}
