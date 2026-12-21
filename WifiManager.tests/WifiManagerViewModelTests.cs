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

        [Fact]
        public void ShouldDisplayDescoveredNetworks_WhenScanIsCompleted()
        {
            var scanner = new SpyWifiScanner();
            scanner.Networks = new List<string> { "Home_Wifi"};

            var viewModel = new WifiManagerViewModel(scanner);

            viewModel.Initialize();

            Assert.Single(viewModel.WifiList);
            Assert.Contains("Home_Wifi", viewModel.WifiList);
        }
    }
}
