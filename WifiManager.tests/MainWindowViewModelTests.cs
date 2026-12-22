using WifiManager.tests.TestDoubles;
using WifiManager.ViewModels;

namespace WifiManager.tests
{
    public class MainWindowViewModelTests
    {
        private readonly SpyWifiScanner _scanner;
        private readonly MainWindowViewModel _viewModel;

        public MainWindowViewModelTests()
        {
            _scanner = new SpyWifiScanner();
            _viewModel = new MainWindowViewModel(_scanner);
        }

        [Fact]
        public void List_Title_is_Wifi_List()
        {
            Assert.Equal("Wifi List", _viewModel.Title);
        }

        [Fact]
        public void Wifi_List_is_Initially_Empty()
        {
            Assert.Empty(_viewModel.AvailableNetworks);
        }

        [Fact]
        public async Task Initialization_Requests_a_Wifi_Scan()
        {
            await _viewModel.InitializeAsync();

            Assert.True(_scanner.ScanWasCalled);
        }

        [Theory]
        [InlineData("Home_Wifi")]
        [InlineData("Home_Wifi", "Office_Wifi", "Cafe_Wifi")]
        public async Task Wifi_List_Contains_All_Discovered_Networks(params string[] networks)
        {
            _scanner.Networks = networks.ToList();

            await _viewModel.InitializeAsync();

            Assert.Equal(networks.Length, _viewModel.AvailableNetworks.Count);

            foreach (var network in networks)
            {
                Assert.Contains(network, _viewModel.AvailableNetworks);
            }
        }

        [Fact]
        public async Task Duplicate_Networks_Appear_Only_Once()
        {
            _scanner.Networks = new List<string> { "Home_Wifi", "Office_Wifi", "Home_Wifi" };

            await _viewModel.InitializeAsync();

            Assert.Equal(2, _viewModel.AvailableNetworks.Count);
            Assert.Contains("Home_Wifi", _viewModel.AvailableNetworks);
            Assert.Contains("Office_Wifi", _viewModel.AvailableNetworks);
        }

        [Fact]
        public async Task Empty_Network_Name_Displays_as_Hidden_Network()
        {
            _scanner.Networks = new List<string> { "" };

            await _viewModel.InitializeAsync();

            Assert.Equal("Hidden Network", Assert.Single(_viewModel.AvailableNetworks));
        }

        [Fact]
        public async Task Empty_Scan_Displays_No_Networks_Found()
        {
            await _viewModel.InitializeAsync();

            Assert.Empty(_viewModel.AvailableNetworks);
            Assert.Equal("No networks found", _viewModel.StatusMessage);
        }

        [Fact]
        public void Scanning_is_Initially_Inactive()
        {
            Assert.False(_viewModel.IsScanning);
        }

        [Fact]
        public async Task Scanning_Flag_is_True_during_a_Scan()
        {
            _scanner.DelayCompletion();

            var scanTask = _viewModel.InitializeAsync();

            Assert.True(_viewModel.IsScanning);

            _scanner.CompleteScan();
            await scanTask;
        }

        [Fact]
        public async Task Scanning_Stops_after_a_Successful_Scan()
        {
            await _viewModel.InitializeAsync();

            Assert.False(_viewModel.IsScanning);
        }

        [Fact]
        public async Task Failed_Scan_Displays_an_Error_Message()
        {
            _scanner.ExceptionToThrow = new Exception("Scan failed");

            await _viewModel.InitializeAsync();

            Assert.Equal("Unable to scan for networks", _viewModel.StatusMessage);
        }

        [Fact]
        public async Task Scanning_Stops_after_Failure()
        {
            _scanner.ExceptionToThrow = new Exception("Scan failed");
              
            await _viewModel.InitializeAsync();
            Assert.False(_viewModel.IsScanning);
        }

        [Fact]
        public async Task Adding_a_Network_Raises_Collection_Changed()
        {
            _scanner.Networks = new List<string> { "Home_Wifi", "Office_Wifi" };
            
            bool NotificationReceived = false;

            _viewModel.AvailableNetworks.CollectionChanged += (sender, args) =>
            {
                NotificationReceived = true;
            };

            await _viewModel.InitializeAsync();

            Assert.True(NotificationReceived);
        }
    }
}
