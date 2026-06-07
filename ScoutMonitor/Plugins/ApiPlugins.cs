using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using ScoutMonitor.Configuration;
using ScoutMonitor.Interfaces;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Plugins;

public class ApiPlugin : IMonitorPlugin
{
    public string Name => "REST API Plugin";

    private HttpClient? _httpClient;
    private string? _apiEndPoint;

    public void Initialize(IConfiguration configuration)
    {
        try
        {
            // Load REST API plugin settings from configuration
            var settings = configuration.GetSection("AppSettings:RestApi").Get<RestApiSettings>();

            if(settings == null)
            {
                Console.WriteLine("Warning: API Plugin settings not found or incomplete in configuration");
                settings = new RestApiSettings
                {
                    EndPoint = "https://webhook.site/038b1381-3728-4035-905e-b58ffcdd5495",
                    TimeOutSeconds = "10"
                };
            }

            _apiEndPoint = settings.EndPoint;

            var timeoutSeconds = 10; // default timeout

            if(settings.TimeOutSeconds != null && int.TryParse(settings.TimeOutSeconds, out var parsedTimeout))
            {
                timeoutSeconds = parsedTimeout;
            }

            // create HttpClient with specified timeout
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(timeoutSeconds)
            };

            Console.WriteLine($"REST API Plugin initialized. Endpoint: {_apiEndPoint}, Timeout: {timeoutSeconds}s");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error initializing REST API Plugin: {ex.Message}");
            throw;
        }
    }

    public void OnMetricsUpdate(SystemMetrics metrics)
    {
        try
        {
            if(_httpClient == null || string.IsNullOrEmpty(_apiEndPoint))
            {
                Console.WriteLine("Error: REST API Plugin is not properly initialized. Skipping metrics update.");
                return;
            }

            var payload = new
            {
                cpu = metrics.CpuUsagePercentage,
                ram_used_mb = metrics.RamUsageMb,
                disk_used_mb = metrics.DiskUsageMb,
                timestamp = DateTime.UtcNow
            };

            // serialize payload to JSON
            var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                WriteIndented = false // compact format
            });

            // create StringContent for JSON payload
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // make POST request to API endpoint
            var response = _httpClient.PostAsync(_apiEndPoint, content).Result;

            if(response.IsSuccessStatusCode)
            {
                Console.WriteLine($"✓ Metrics sent to API. Status: {response.StatusCode}");
            }
            else
            {
                Console.WriteLine($"✗ API returned error. Status: {response.StatusCode}");
            }

            response.Dispose();
        }
        catch (TaskCanceledException ex)
        {
            // This exception is thrown when a timeout occurs
            Console.WriteLine($"Error: REST API request timed out. {ex.Message}");
        }
        catch (HttpRequestException ex)
        {
            // network errors (timeout, connection, refused)
            Console.WriteLine($"Error sending metrics to REST API: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending metrics to API: {ex.Message}");
        }
    }

    public void Shutdown()
    {
        try
        {
            _httpClient?.Dispose();
            _httpClient = null;
            
            Console.WriteLine("REST API Plugin shutdown successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error shutting down REST API Plugin: {ex.Message}");
        }
    }


}