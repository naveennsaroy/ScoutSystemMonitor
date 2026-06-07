using ScoutMonitor.Tests.Fakes;
using ScoutMonitor.Tests.Helpers;

namespace ScoutMonitor.Services.Tests;

public class MonitoringServiceTests
{
    [Fact]
    public void Test_ConstructorWithNullCollector_ThrowArgumentNullException()
    {
        var config = TestConfigurationFactory.Create();

        Assert.Throws<ArgumentNullException>(() =>
            new MonitoringService(null!, config));
    }

    [Fact]
    public void Test_ConstructorWithNullConfiguration_ThrowArgumentNullException()
    {
        var collector = new FakeMetricsCollector();

        Assert.Throws<ArgumentNullException>(() =>
            new MonitoringService(collector, null!));
    }

    [Fact]
    public void Test_ConstructorWithValidArguments_ShouldInitializeService()
    {
        var collector = new FakeMetricsCollector();
        var config = TestConfigurationFactory.Create();

        var service = new MonitoringService(collector, config);

        Assert.False(service.IsRunning);
    }

    [Fact]
    public void Test_RegisterPlugin_WithNullPlugin_ThrowArgumentNullException()
    {
        var service = new MonitoringService(
            new FakeMetricsCollector(),
            TestConfigurationFactory.Create());

        Assert.Throws<ArgumentNullException>(() =>
            service.RegisterPlugin(null!));
    }

    [Fact]
    public void Test_StartMonitoring_SetIsRunningTrue()
    {
        var service = new MonitoringService(
            new FakeMetricsCollector(),
            TestConfigurationFactory.Create());

        service.StartMonitoring();

        Assert.True(service.IsRunning);

        service.StopMonitoring();
    }

    [Fact]
    public void Test_StartMonitoring_InitializeRegisteredPlugins()
    {
        var plugin = new FakePlugin();

        var service = new MonitoringService(
            new FakeMetricsCollector(),
            TestConfigurationFactory.Create());

        service.RegisterPlugin(plugin);

        service.StartMonitoring();

        Assert.True(plugin.InitializeCalled);

        service.StopMonitoring();
    }

    [Fact]
    public void Test_StopMonitoring_SetIsRunningFalse()
    {
        var service = new MonitoringService(
            new FakeMetricsCollector(),
            TestConfigurationFactory.Create());

        service.StartMonitoring();
        service.StopMonitoring();

        Assert.False(service.IsRunning);
    }

    [Fact]
    public void Test_StopMonitoring_ShutdownPlugins()
    {
        var plugin = new FakePlugin();

        var service = new MonitoringService(
            new FakeMetricsCollector(),
            TestConfigurationFactory.Create());

        service.RegisterPlugin(plugin);

        service.StartMonitoring();
        service.StopMonitoring();

        Assert.True(plugin.ShutdownCalled);
    }

    [Fact]
    public void Test_StartMonitoring_NotifyRegisteredPlugins()
    {
        var plugin = new FakePlugin();

        var service = new MonitoringService(
            new FakeMetricsCollector(),
            TestConfigurationFactory.Create());

        service.RegisterPlugin(plugin);

        service.StartMonitoring();

        Thread.Sleep(1500);

        Assert.True(plugin.MetricsReceived);

        service.StopMonitoring();
    }
}