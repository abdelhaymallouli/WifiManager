using WifiManager.Services;

namespace WifiManager.tests.TestDoubles
{
    internal class SpyWifiScanner : IWifiScanner
    {
        public List<string> Networks { get; set; } = new();
        public bool ScanWasCalled { get; private set; }

        public List<string> Scan()
        {
            ScanWasCalled = true;
            return Networks;
        }
    }
}
