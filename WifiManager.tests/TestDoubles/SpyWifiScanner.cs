using WifiManager.Services;

namespace WifiManager.tests.TestDoubles
{
    internal class SpyWifiScanner : IWifiScanner
    {
        public bool ScanWasCalled { get; private set; }

        public void Scan()
        {
            ScanWasCalled = true;
        }
    }
}
