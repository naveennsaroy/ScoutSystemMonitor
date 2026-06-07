using ScoutMonitor.Interfaces;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Tests.Fakes;

public class FakeMetricsCollector : IMetricsCollector
{
    public SystemMetrics CollectMetrics()
    {
        return new SystemMetrics
        {
            CpuUsagePercentage = 50,
            RamUsageMb = 4000,
            RamTotalMb = 8000,
            DiskUsageMb = 10000,
            DiskTotalMb = 20000
        };
    }
}