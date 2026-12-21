using WifiManager.ViewModels;

namespace WifiManager.tests
{
    public class WifiManagerTests
    {
        [Fact]
        public void WifiManager_ShouldHaveCorrectWifiTitle()
        {
            var ViewModel = new WifiManagerViewModel();

            var result = ViewModel.WifiTitle;

            Assert.Equal("Wifi List", result);
        }

        [Fact]
        public void WifiListShouldBeEmptyInitially()
        {
            var ViewModel = new WifiManagerViewModel();

            var result = ViewModel.WifiList;

            Assert.Empty(result);
        }
    }
}
