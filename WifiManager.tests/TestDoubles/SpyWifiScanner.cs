using WifiManager.Models;
using WifiManager.Services;

namespace WifiManager.tests.TestDoubles
{
    internal class SpyWifiScanner : IWifiScanner
    {
        public bool ScanWasCalled { get; private set; }

        private IReadOnlyList<WifiNetwork> _networks = [];

        public void SetNetworks(params string[] names) => _networks = names.Select(name => new WifiNetwork(name)).ToList();
        public void SetNetworks(params WifiNetwork[] networks)
        {
            _networks = networks;
        }

        public Exception? ExceptionToThrow { get; set; }

        private TaskCompletionSource<IReadOnlyList<WifiNetwork>>? _completionSource;

        public void DelayCompletion()
        {
            _completionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public void CompleteScan()
        {
            _completionSource?.SetResult(_networks);
        }

        public Task<IReadOnlyList<WifiNetwork>> ScanAsync()
        {
            ScanWasCalled = true;

            if (ExceptionToThrow != null)
            {
                return Task.FromException<IReadOnlyList<WifiNetwork>>(ExceptionToThrow);
            }

            return _completionSource?.Task 
                ?? Task.FromResult(_networks);
        }
    }
}
