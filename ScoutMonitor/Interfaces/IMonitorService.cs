namespace ScoutMonitor.Interfaces;

public interface IMonitorService
{
    void StartMonitoring();
    void StopMonitoring();
    void RegisterPlugin(IMonitorPlugin plugin);
    bool IsRunning { get; }
}