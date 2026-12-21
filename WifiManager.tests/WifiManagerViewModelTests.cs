using WifiManager.tests.TestDoubles;
using WifiManager.ViewModels;

namespace WifiManager.tests
{
    public class WifiManagerViewModelTests
    {
        [Fact]
        public void WifiManager_ShouldHaveCorrectWifiTitle()
        {
            var viewModel = new WifiManagerViewModel(new SpyWifiScanner());

            var result = viewModel.WifiListTitle;

            Assert.Equal("Wifi List", result);
        }

        [Fact]
        public void WifiListShouldBeEmptyInitially()
        {
            var viewModel = new WifiManagerViewModel(new SpyWifiScanner());

            var result = viewModel.WifiList;

            Assert.Empty(result);
        }

        [Fact]
        public void ShouldRequestWifiScan_WhenInitialized()
       {
            var scanner = new SpyWifiScanner(); 
            var viewModel = new WifiManagerViewModel(scanner);
            viewModel.Initialize();

            Assert.True(scanner.ScanWasCalled);
        }

        [Theory]
        [InlineData("Home_Wifi")]
        [InlineData("Home_Wifi", "Office_Wifi", "Cafe_Wifi")]
        public void ShouldPopulateWifiList_WhenNetworksAreDiscovered(params string[] networks)
        {
            var scanner = new SpyWifiScanner();
            scanner.Networks = networks.ToList();

            var viewModel = new WifiManagerViewModel(scanner);

            viewModel.Initialize();

            Assert.Equal(networks.Length, viewModel.WifiList.Count);

            foreach (var network in networks)
            {
                Assert.Contains(network, viewModel.WifiList);
            }
        }

        [Fact]
        public void ShouldRemoveDuplicateNetwoks_WhenScanCompletes()
        {
            var scanner = new SpyWifiScanner();
            scanner.Networks = new List<string> 
            { "Home_Wifi",
              "Office_Wifi",
              "Home_Wifi" };


            var viewModel = new WifiManagerViewModel(scanner);

            viewModel.Initialize();

            Assert.Equal(2, viewModel.WifiList.Count);
            Assert.Contains("Home_Wifi", viewModel.WifiList);
            Assert.Contains("Office_Wifi", viewModel.WifiList);
        }
    }
}
