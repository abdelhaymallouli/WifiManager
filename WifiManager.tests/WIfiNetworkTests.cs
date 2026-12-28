using WifiManager.Models;

namespace WifiManager.tests;


public class WifiNetworkTests
{
    [Fact]
    public void Unnamed_Networks_Display_Hidden_Network()
    {
        var network = new WifiNetwork(string.Empty);

        Assert.Equal("Hidden Network", network.DisplayName);
    }

    [Fact]
    public void Network_Keeps_Signal_Strength()
    {
        var network = new WifiNetwork("Home", 80);

        Assert.Equal(80, network.SignalStrength);
    }

    [Theory]
    [InlineData(NetworkSecurity.Open)]
    [InlineData(NetworkSecurity.Secured)]
    public void Network_Keeps_its_Security_Status(NetworkSecurity security)
    {
        var network = new WifiNetwork("Home", Security :security);

        Assert.Equal(security, network.Security);
    }

    [Fact]
    public void Network_Security_is_Unknown_by_Default()
    {
        var network = new WifiNetwork("Home");

        Assert.Equal(NetworkSecurity.Unknown, network.Security);
    }
}
