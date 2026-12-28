using WifiManager.Models;
using WifiManager.Services;
using WifiManager.tests.TestDoubles;
using WifiManager.ViewModels;

namespace WifiManager.tests;

public class ConnectionTests
{
    private readonly SpyWifiScanner _scanner = new();
    private readonly FakeConnection _connection = new();
    private readonly MainWindowViewModel _model;
    private readonly WifiNetwork _home = new("Home", 81, NetworkSecurity.Secured);

    public ConnectionTests()
    {
        _model = new MainWindowViewModel(_scanner, _connection);
    }

    [Fact]
    public async Task Selection_Survives_Signal_Changes_but_Not_a_Missing_Network()
    {
        _scanner.SetNetworks(_home, _home with { Security = NetworkSecurity.Open });
        await _model.RefreshNetworksAsync();
        Assert.Equal(2, _model.AvailableNetworks.Count);
        Assert.False(_model.CanConnect);
        _model.SelectedNetwork = _home;

        _scanner.SetNetworks(_home with { SignalStrength = 35 });
        await _model.RefreshNetworksAsync();
        Assert.Equal(35, _model.SelectedNetwork?.SignalStrength);

        _scanner.SetNetworks("Other");
        await _model.RefreshNetworksAsync();
        Assert.Null(_model.SelectedNetwork);
        Assert.False(_model.CanConnect);
    }

    [Fact]
    public async Task Empty_Password_Does_Not_Start_a_Secured_Connection()
    {
        _model.SelectedNetwork = _home;
        Assert.True(_model.RequiresPassword);
        await _model.ConnectAsync("");
        Assert.Equal(0, _connection.Requests);
        Assert.NotEmpty(_model.StatusMessage);
    }

    [Fact]
    public async Task Open_Network_Connects_Once_and_Only_After_Confirmation()
    {
        var network = _home with { Security = NetworkSecurity.Open };
        _model.SelectedNetwork = network;
        Assert.False(_model.RequiresPassword);
        var attempt = _model.ConnectAsync("");
        await _model.ConnectAsync("");
        Assert.Equal(1, _connection.Requests);
        Assert.Null(_model.ConnectedNetwork);
        Assert.False(_model.CanConnect);
        _connection.Active = network;
        _connection.Completion.SetResult();
        await attempt;
        Assert.Equal(network, _model.ConnectedNetwork);
        Assert.True(_model.CanDisconnect);
    }

    [Fact]
    public async Task Wrong_Network_Does_Not_Count_as_Success()
    {
        _model.SelectedNetwork = _home;
        _connection.Active = new WifiNetwork("Office");
        _connection.Completion.SetResult();
        await _model.ConnectAsync("test-only");
        Assert.Equal("Office", _model.ConnectedNetwork?.Name);
        Assert.NotEmpty(_model.StatusMessage);
        Assert.True(_model.CanConnect);
    }

    [Fact]
    public async Task Timeout_Allows_Retry()
    {
        _model.SelectedNetwork = _home;
        _connection.Completion.SetException(new TimeoutException());
        await _model.ConnectAsync("test-only");
        Assert.Contains("timed out", _model.StatusMessage);
        Assert.True(_model.CanConnect);
    }

    [Fact]
    public async Task Disconnect_Clears_the_Confirmed_Connection()
    {
        _connection.Active = _home;
        await _model.UpdateConnectionAsync();
        Assert.True(_model.CanDisconnect);
        await _model.DisconnectAsync();
        Assert.Null(_model.ConnectedNetwork);
        Assert.False(_model.CanDisconnect);
    }

    [Fact]
    public async Task Failed_Disconnect_Preserves_the_Actual_Connection()
    {
        _connection.Active = _home;
        _connection.RefuseDisconnect = true;
        await _model.UpdateConnectionAsync();
        await _model.DisconnectAsync();
        Assert.Equal(_home, _model.ConnectedNetwork);
        Assert.NotEmpty(_model.StatusMessage);
    }

    private sealed class FakeConnection : IWifiConnection
    {
        public TaskCompletionSource Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public WifiNetwork? Active { get; set; }
        public bool RefuseDisconnect { get; set; }
        public int Requests { get; private set; }
        public Task<WifiNetwork?> CurrentAsync() => Task.FromResult(Active);
        public Task ConnectAsync(WifiNetwork network, string password)
        {
            Requests++;
            return Completion.Task;
        }
        public Task DisconnectAsync(WifiNetwork network)
        {
            if (!RefuseDisconnect) Active = null;
            return Task.CompletedTask;
        }
    }
}
