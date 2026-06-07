using Microsoft.Extensions.Configuration;
using ScoutMonitor.Interfaces;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Tests.Fakes;

public class FakePlugin : IMonitorPlugin
{
    public string Name => "Fake Plugin";

    public bool InitializeCalled { get; private set; }
    public bool ShutdownCalled { get; private set; }
    public bool MetricsReceived { get; private set; }

    public void Initialize(IConfiguration configuration)
    {
        InitializeCalled = true;
    }

    public void OnMetricsUpdate(SystemMetrics metrics)
    {
        MetricsReceived = true;
    }

    public void Shutdown()
    {
        ShutdownCalled = true;
    }
}