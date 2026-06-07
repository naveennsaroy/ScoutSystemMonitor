using Microsoft.Extensions.Configuration;
using ScoutMonitor.Factory; 
using ScoutMonitor.Interfaces;
using ScoutMonitor.Plugins;
using ScoutMonitor.Services;

namespace ScoutMonitor
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║        ScoutMonitor - Starting...          ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.WriteLine();
                
                Console.WriteLine("→ Loading configuration from appsettings.json...");
                
                var configuration = new ConfigurationBuilder()
                    // Add appsettings.json from current directory
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
                    .Build();

                Console.WriteLine("✓ Configuration loaded successfully");
                Console.WriteLine();
                
                Console.WriteLine("→ Detecting operating system and creating resource collector...");
                
                IMetricsCollector metricsCollector = MetricsCollectorFactory.CreateCollector();
                Console.WriteLine($"✓ Metrics collector created for: {GetOSName()}");
                Console.WriteLine();
                
                Console.WriteLine("→ Creating MonitoringService...");
                
                var monitoringService = new MonitoringService(metricsCollector, configuration);
                
                Console.WriteLine("✓ MonitoringService created");
                Console.WriteLine();
                
                Console.WriteLine("→ Registering plugins...");
                
                // Plugin 1: File Logger
                // Writes metrics to a JSON file for historical data
                var fileLoggerPlugin = new FileLoggerPlugin();
                monitoringService.RegisterPlugin(fileLoggerPlugin);
                
                // Plugin 2: REST API
                // POSTs metrics to an external API endpoint
                var apiPlugin = new ApiPlugin();
                monitoringService.RegisterPlugin(apiPlugin);
                
                Console.WriteLine("✓ All plugins registered");
                Console.WriteLine();
                
                Console.WriteLine("→ Starting monitoring service...");
                monitoringService.StartMonitoring();
                Console.WriteLine();
                
                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║   Monitoring is running...                 ║");
                Console.WriteLine("║   Press Ctrl+C to stop                     ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.WriteLine();

                Console.CancelKeyPress += (sender, e) =>
                {
                    e.Cancel = true;

                    Console.WriteLine();
                    Console.WriteLine("╔════════════════════════════════════════════╗");
                    Console.WriteLine("║   Shutting down...                         ║");
                    Console.WriteLine("╚════════════════════════════════════════════╝");
                    Console.WriteLine();

                    try
                    {
                        monitoringService.StopMonitoring();

                        Console.WriteLine("✓ Monitoring stopped");
                        Console.WriteLine("✓ All plugins shutdown");
                        Console.WriteLine();
                        Console.WriteLine("Thank you for using ScoutSystemMonitor!");
                        
                        Environment.Exit(0);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error during shutdown: {ex.Message}");
                        Environment.Exit(1);
                    }
                };
                while (true)
                {
                    System.Threading.Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine();
                Console.WriteLine("╔════════════════════════════════════════════╗");
                Console.WriteLine("║   FATAL ERROR                              ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Details: {ex}");
                Environment.Exit(1);
            }
        }
        static string GetOSName()
        {
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                System.Runtime.InteropServices.OSPlatform.Windows))
                return "Windows";
            
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                System.Runtime.InteropServices.OSPlatform.OSX))
                return "macOS";
            
            if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(
                System.Runtime.InteropServices.OSPlatform.Linux))
                return "Linux";
            
            return "Unknown OS";
        }
    }
}