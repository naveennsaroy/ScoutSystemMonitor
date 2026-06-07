using ScoutMonitor.Interfaces;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Infrastructure;

public class LinuxMetricsCollector : IMetricsCollector
{
    public SystemMetrics CollectMetrics()
        {
            // Implement Linux-specific metric collection here
            throw new NotImplementedException(
                "Linux metrics collection not yet implemented. " +
                "This would read from /proc/stat, /proc/meminfo, and run df command.");
        }
}