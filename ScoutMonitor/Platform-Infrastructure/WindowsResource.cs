using ScoutMonitor.Interfaces;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Infrastructure;

public class WindowsMetricsCollector : IMetricsCollector
{
    public SystemMetrics CollectMetrics()
    {
        throw new NotImplementedException(
            "Windows metrics collection is not implemented yet. This is a placeholder for future implementation." +
            "This will use PerformanceCounter to gather CPU/RAM, and DriveInfo for Disk usage data."
        );
    }
}