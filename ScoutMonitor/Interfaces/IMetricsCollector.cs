using ScoutMonitor.Shared;

namespace ScoutMonitor.Interfaces;

public interface IMetricsCollector
{
    SystemMetrics CollectMetrics();
}