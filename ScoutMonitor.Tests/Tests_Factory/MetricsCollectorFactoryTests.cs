using ScoutMonitor.Infrastructure;

namespace ScoutMonitor.Factory.Tests;
public class MetricsCollectorFactoryTests
{
    [Fact]
    public void Test_CreateCollector_ShouldReturnValidCollector()
    {
        var collector = MetricsCollectorFactory.CreateCollector();

        Assert.IsType<MacOSMetricsCollector>(collector);
    }
}