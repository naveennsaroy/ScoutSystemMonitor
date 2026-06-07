using Microsoft.Extensions.Configuration;
using ScoutMonitor.Configuration;
using ScoutMonitor.Interfaces;

namespace ScoutMonitor.Services;

public class MonitoringService : IMonitorService
{
    private readonly IMetricsCollector _metricsCollector;
    private readonly IConfiguration _configuration;
    private readonly List<IMonitorPlugin> _plugins = new();
    private Timer? _monitoringTimer;

    public bool IsRunning { get; private set; }
    public MonitoringService(IMetricsCollector metricsCollector, IConfiguration configuration)
    {
        _metricsCollector = metricsCollector ?? throw new ArgumentNullException(nameof(metricsCollector));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        IsRunning = false;
    }

    public void StartMonitoring()
    {
        // prevent calling start() twice
        if (IsRunning)
        {
            Console.WriteLine("Monitoring is already running.");
            return;
        }

        try
        {
            // load configuration settings
            var settings = _configuration.GetSection("AppSettings").Get<AppSettings>();
            if(settings == null)
            {
                Console.WriteLine("Warning: App settings not found in configuration. Using default values.");
                settings = new AppSettings
                {
                    MonitoringIntervalSeconds = 5
                };
            }

            Console.WriteLine($"Starting monitoring with interval: {settings.MonitoringIntervalSeconds} seconds.");
            Console.WriteLine($"Registered Plugins: {_plugins.Count}");

            // initialize plugins
            foreach(var plugin in _plugins)
            {
                try
                {
                    Console.WriteLine($"Initializing plugin: {plugin.Name}");
                    plugin.Initialize(_configuration);
                }
                catch (Exception ex)
                {
                    // log error but continue initializing other plugins
                    Console.WriteLine($"Error initializing plugin {plugin.Name}: {ex.Message}");
                }
            }

            _monitoringTimer = new Timer(
                callback: _ => CollectAndNotifyPlugins(),
                state: null,
                dueTime: TimeSpan.Zero,
                period: TimeSpan.FromSeconds(settings.MonitoringIntervalSeconds)
            );

            IsRunning = true;
            Console.WriteLine("Monitoring started successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error occurred while fetching app settings: {ex.Message}");
            IsRunning = false;
        }
    }

    public void StopMonitoring()
    {
        if (!IsRunning)
        {
            Console.WriteLine("Monitoring is not running.");
            return;
        }

        try
        {
            Console.WriteLine("Stopping monitoring...");
            
            _monitoringTimer?.Dispose();
            _monitoringTimer = null;

            // shutdown all plugins
            foreach(var plugin in _plugins)
            {
                try
                {
                    Console.WriteLine($"Shutting down plugin: {plugin.Name}");
                    plugin.Shutdown();
                }
                catch (Exception ex)
                {
                    // log error but continue shutting down other plugins
                    Console.WriteLine($"Error shutting down plugin {plugin.Name}: {ex.Message}");
                }
            }

            IsRunning = false;
            Console.WriteLine("Monitoring stopped successfully.");
        }
        
        catch (Exception ex)
        {
            Console.WriteLine($"Error occurred while stopping monitoring: {ex.Message}");
        }
    }

    public void RegisterPlugin(IMonitorPlugin plugin)
    {
        if (plugin == null)
        {
            throw new ArgumentNullException(nameof(plugin));
        }

        if (IsRunning)
        {
            Console.WriteLine("Warning:Cannot register plugin while monitoring is running. Please stop monitoring first.");
            return;
        }
        
        _plugins.Add(plugin);
        Console.WriteLine($"Plugin {plugin.Name} registered successfully.");
    }

    private void CollectAndNotifyPlugins()
    {
        try
        {
            var metrics = _metricsCollector.CollectMetrics();
            Console.WriteLine(metrics.ToString());
            foreach(var plugin in _plugins)
            {
                try
                {
                    plugin.OnMetricsUpdate(metrics);
                }
                catch (Exception ex)
                {
                    // log error but continue notifying other plugins
                    Console.WriteLine($"Error updating plugin {plugin.Name}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error collecting system resource data: {ex.Message}");
        }
    }
}