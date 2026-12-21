using WifiManager.Services;

namespace WifiManager.tests.TestDoubles
{
    internal class SpyWifiScanner : IWifiScanner
    {
        public bool ScanWasCalled { get; private set; }

        public List<string> Networks { get; set; } = new();

        private TaskCompletionSource<List<string>>? _completionSource;

        public void DelayCompletion()
        {
            _completionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public void CompleteScan()
        {
            _completionSource?.SetResult(Networks);
        }

        public Task<List<string>> ScanAsync()
        {
            ScanWasCalled = true;
            return _completionSource?.Task 
                ?? Task.FromResult(Networks);
        }
    }
}
