namespace ScoutMonitor.Configuration;

public class AppSettings
{
    public int MonitoringIntervalSeconds { get; set; } = 5;
    public RestApiSettings? RestApi { get; set; } = new();
    public FileLoggingSettings? FileLogging { get; set; } = new();
}

public class RestApiSettings
{
    public string? EndPoint { get; set; } = String.Empty;
    public string? TimeOutSeconds { get; set; } = String.Empty;
}

public class FileLoggingSettings
{
    public string? LogDirectory { get; set; } = String.Empty;
    public string? LogFileName { get; set; } = String.Empty;
}