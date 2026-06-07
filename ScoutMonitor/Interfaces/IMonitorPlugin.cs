using Microsoft.Extensions.Configuration;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Interfaces;

public interface IMonitorPlugin
{
    string Name { get; }
    void Initialize(IConfiguration configuration);
    void OnMetricsUpdate(SystemMetrics metrics);
    void Shutdown();
}