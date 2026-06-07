using System.Text.Json;
using Microsoft.Extensions.Configuration;
using ScoutMonitor.Configuration;
using ScoutMonitor.Interfaces;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Plugins;

public class FileLoggerPlugin : IMonitorPlugin
{
    public string Name => "File Logger Plugin";
    private StreamWriter? _filestream;
    private string? _logFilePath;

    public void Initialize(IConfiguration configuration)
    {
        try
        {
            // load file logging settings from configuration
            var settings = configuration.GetSection("AppSettings:FileLogging").Get<FileLoggingSettings>();

            if(settings == null)
            {
                Console.WriteLine("Warning: FileLogging settings not found in configuration.");
                settings = new FileLoggingSettings
                {
                    LogDirectory = "./Logs",
                    LogFileName = "system_metrics_log.json"
                };
            }

            var logDirectory = settings.LogDirectory ?? "./Logs";
            Directory.CreateDirectory(logDirectory); // ensure log directory exists

            var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            var fileName = settings.LogFileName ?? "system_metrics.json";

            fileName = Path.GetFileNameWithoutExtension(fileName);

            _logFilePath = Path.Combine(logDirectory, $"{fileName}_{timestamp}.json");

            _filestream = new StreamWriter(_logFilePath, append: true)
            {
                AutoFlush = true
            };

            Console.WriteLine($"FileLoggerPlugin initialized. Logging to: {_logFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing FileLoggerPlugin: {ex.Message}");
            throw;
        }
    }

    public void OnMetricsUpdate(SystemMetrics metrics)
    {
        try
        {
            if(_filestream == null)
            {
                Console.WriteLine("Error: File stream is not initialized in FileLoggerPlugin");
                return;
            }

            var logEntry = new
            {
                CpuUsagePercentage = metrics.CpuUsagePercentage,
                RamUsageMb = metrics.RamUsageMb,
                DiskUsageMb = metrics.DiskUsageMb,
                Timestamp = DateTime.Now,
            };

            var json = JsonSerializer.Serialize(logEntry, new JsonSerializerOptions
            {
                WriteIndented = false
            });

            _filestream.WriteLine(json);
            _filestream.Flush();

            Console.WriteLine($"✓ Metrics logged to {Path.GetFileName(_logFilePath)}");
        }

        catch (Exception ex)
        {
            Console.WriteLine($"Error writing metrics to file in FileLoggerPlugin: {ex.Message}");
        }
    }

    public void Shutdown()
    {
        // No cleanup needed for file logging
        try
        {
            _filestream?.Flush();
            _filestream?.Close();
            
            _filestream?.Dispose();
            _filestream = null;

            Console.WriteLine($"File Logger stopped. Log saved to: {_logFilePath}");
        }

        catch (Exception ex)
        {
            Console.WriteLine($"Error shutting down FileLoggerPlugin: {ex.Message}");
        }
    }
}