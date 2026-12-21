using WifiManager.tests.TestDoubles;
using WifiManager.ViewModels;

namespace WifiManager.tests
{
    public class WifiManagerViewModelTests
    {
        private readonly SpyWifiScanner _scanner;
        private readonly WifiManagerViewModel _viewModel;

        public WifiManagerViewModelTests()
        {
            _scanner = new SpyWifiScanner();
            _viewModel = new WifiManagerViewModel(_scanner);
        }

        [Fact]
        public void WifiManager_ShouldHaveCorrectWifiTitle()
        {
            Assert.Equal("Wifi List", _viewModel.WifiListTitle);
        }

        [Fact]
        public void WifiListShouldBeEmptyInitially()
        {
            Assert.Empty(_viewModel.WifiList);
        }

        [Fact]
        public async Task ShouldRequestWifiScan_WhenInitialized()
        {
            await _viewModel.InitializeAsync();

            Assert.True(_scanner.ScanWasCalled);
        }

        [Theory]
        [InlineData("Home_Wifi")]
        [InlineData("Home_Wifi", "Office_Wifi", "Cafe_Wifi")]
        public async Task ShouldPopulateWifiList_WhenNetworksAreDiscovered(params string[] networks)
        {
            _scanner.Networks = networks.ToList();

            await _viewModel.InitializeAsync();

            Assert.Equal(networks.Length, _viewModel.WifiList.Count);

            foreach (var network in networks)
            {
                Assert.Contains(network, _viewModel.WifiList);
            }
        }

        [Fact]
        public async Task ShouldRemoveDuplicateNetworks_WhenScanCompletes()
        {
            _scanner.Networks = new List<string> { "Home_Wifi", "Office_Wifi", "Home_Wifi" };

            await _viewModel.InitializeAsync();

            Assert.Equal(2, _viewModel.WifiList.Count);
            Assert.Contains("Home_Wifi", _viewModel.WifiList);
            Assert.Contains("Office_Wifi", _viewModel.WifiList);
        }

        [Fact]
        public async Task ShouldDisplayHiddenNetworks_WhenScanCompletes()
        {
            _scanner.Networks = new List<string> { "" };

            await _viewModel.InitializeAsync();

            Assert.Equal("Hidden Network", Assert.Single(_viewModel.WifiList));
        }

        [Fact]
        public async Task ShouldDisplayMessage_WhenNoNetworksAreFound()
        {
            await _viewModel.InitializeAsync();

            Assert.Empty(_viewModel.WifiList);
            Assert.Equal("No networks found", _viewModel.StatusMessage);
        }

        [Fact]
        public void ShouldNotBeScanning_WhenViewModelIsCreated()
        {
            Assert.False(_viewModel.IsScanning);
        }

        [Fact]
        public async Task ShouldBeScanning_WhenScanIsInProgress()
        {
            _scanner.DelayCompletion();

            var scanTask = _viewModel.InitializeAsync();

            Assert.True(_viewModel.IsScanning);

            _scanner.CompleteScan();
            await scanTask;
        }

        [Fact]
        public async Task ShouldStopScanning_WhenScanCompletes()
        {
            await _viewModel.InitializeAsync();

            Assert.False(_viewModel.IsScanning);
        }

        [Fact]
        public async Task ShouldDisplayErrorMessage_WhenScanFails()
        {
            _scanner.ExceptionToThrow = new Exception("Scan failed");

            await _viewModel.InitializeAsync();

            Assert.Equal("Unable to scan for networks", _viewModel.StatusMessage);
        }

        [Fact]
        public async Task ShouldStopScanning_WhenScanFails()
        {
            _scanner.ExceptionToThrow = new Exception("Scan failed");
              
            await _viewModel.InitializeAsync();
            Assert.False(_viewModel.IsScanning);
        }
    }
}
