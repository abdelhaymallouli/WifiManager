using WifiManager.Models;

namespace WifiManager.tests;


public class WIfiNetworkTests
{

    [Fact]
    public void Network_Keeps_Signal_Strength()
    {
        var network = new WifiNetwork("Home", 80);

        Assert.Equal(80, network.SignalStrength);
    }
}
