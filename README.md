# Scout System Monitor

## Overview

Scout System Monitor is a cross-platform .NET console application that periodically collects system resource metrics and publishes them through a pluggable notification framework.

The application currently supports:

* CPU usage monitoring
* Memory usage monitoring
* Disk usage monitoring
* File logging plugin
* REST API plugin
* Configuration-driven execution
* Extensible plugin architecture
* Platform-specific metric collectors

The application is designed to be easily extended with additional metric collectors and output plugins without modifying the core monitoring workflow.

---

## Architecture

### Chosen Architecture Pattern

The solution follows a combination of:

1. **Factory Pattern**

   * `MetricsCollectorFactory` is responsible for creating the appropriate `IMetricsCollector` implementation based on the operating system, keeping object creation centralized and extensible.

2. **Strategy Pattern**

   * Different operating systems use different implementations of `IMetricsCollector`.
   * The `MetricsCollectorFactory` selects the appropriate collector at runtime.

3. **Plugin Architecture**

   * Output destinations implement the `IMonitorPlugin` interface.
   * Plugins can be registered dynamically with the monitoring service.
   * Existing plugins:

     * File Logger Plugin
     * REST API Plugin

4. **Dependency Inversion**

   * Core services depend on interfaces (`IMetricsCollector`, `IMonitorPlugin`, `IMonitorService`) instead of concrete implementations.
   * This improves maintainability and testability.

### High-Level Flow

1. Application starts.
2. Factory creates the OS-specific metrics collector.
3. Plugins are registered.
4. Monitoring service starts a timer.
5. On every interval:

   * Metrics are collected.
   * Registered plugins receive the metrics.
6. Plugins process the metrics independently.
7. On shutdown:

   * Timer stops.
   * Plugins are gracefully shut down.

---

## Project Structure

```text
ScoutMonitor
│
├── Program.cs
├── appsettings.json
│
├── Configuration
│   └── AppSettings.cs
│
├── Interfaces
│   ├── IMetricsCollector.cs
│   ├── IMonitorPlugin.cs
│   └── IMonitorService.cs
│
├── SharedMetrics
│   └── SystemMetrics.cs
│
├── MonitorServices
│   └── MonitoringService.cs
│
├── Factory
│   └── MetricsCollectorFactory.cs
│
├── Platform-Infrastructure
│   ├── MacOSResource.cs
│   ├── LinuxResource.cs
│   └── WindowsResource.cs
│
├── Plugins
│   ├── FileLoggerPlugin.cs
│   └── ApiPlugins.cs
│
└── ScoutMonitor.Tests
    ├── MonitoringServiceTests.cs
    ├── MetricsCollectorFactoryTests.cs
    ├── FileLoggerPluginTests.cs
    │
    ├── FakeMethods
    │   ├── FakeMetricsCollector.cs
    │   └── FakePlugins.cs
    │
    └── HelperMethods
        └── TestConfigurationFactory.cs
```
---

## Build Instructions

### Prerequisites

* .NET 10 SDK (or compatible SDK used by the project)
* macOS

### Restore Packages

```bash
dotnet restore
```

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run --project ScoutMonitor
```

---

## Configuration

Configuration is stored in:

```text
appsettings.json
```

Example:

```json
{
  "AppSettings": {
    "MonitoringIntervalMs": 5000,
    "RestApi": {
      "Endpoint": "https://your-endpoint",
      "TimeoutSeconds": 10
    },
    "FileLogging": {
      "LogDirectory": "./Logs",
      "FileName": "system_metrics.json"
    }
  }
}
```

---

## Sample Output

```text
╔════════════════════════════════════════════╗
║        ScoutMonitor - Starting...          ║
╚════════════════════════════════════════════╝

→ Loading configuration from appsettings.json...
✓ Configuration loaded successfully

→ Detecting operating system and creating resource collector...
✓ Metrics collector created for: macOS

→ Creating MonitoringService...
✓ MonitoringService created

→ Registering plugins...
Plugin File Logger Plugin registered successfully.
Plugin REST API Plugin registered successfully.
✓ All plugins registered

→ Starting monitoring service...
Starting monitoring with interval: 5 seconds.
Registered Plugins: 2

Initializing plugin: File Logger Plugin
FileLoggerPlugin initialized. Logging to:
./Logs/_2026-06-07_16-53-36.json

Initializing plugin: REST API Plugin
REST API Plugin initialized.
Endpoint: https://webhook.site/038b1381-3728-4035-905e-b58ffcdd5495
Timeout: 10s

Monitoring started successfully.

╔════════════════════════════════════════════╗
║   Monitoring is running...                 ║
║   Press Ctrl+C to stop                     ║
╚════════════════════════════════════════════╝

cpu: 40.3% | ram_used: 8172/8192 MB (99.8%) | disk_used: 11987/233752 MB (5.1%)
✓ Metrics logged successfully
✓ Metrics sent to API. Status: OK

cpu: 33.8% | ram_used: 8168/8192 MB (99.7%) | disk_used: 11987/233752 MB (5.1%)
✓ Metrics logged successfully
✓ Metrics sent to API. Status: OK

cpu: 25.0% | ram_used: 8168/8192 MB (99.7%) | disk_used: 11987/233752 MB (5.1%)
✓ Metrics logged successfully
✓ Metrics sent to API. Status: OK

^C

╔════════════════════════════════════════════╗
║   Shutting down...                         ║
╚════════════════════════════════════════════╝

Stopping monitoring...

Shutting down plugin: File Logger Plugin
File Logger stopped successfully.

Shutting down plugin: REST API Plugin
REST API Plugin shutdown successfully.

Monitoring stopped successfully.
✓ All plugins shutdown

Thank you for using ScoutMonitor!
```

### Sample Log File

```json
{
  "CpuUsagePercentage": 40.3,
  "RamUsageMb": 8172,
  "DiskUsageMb": 11987,
  "Timestamp": "2026-06-07T16:53:41"
}
```

---

## Design Decisions

The primary goal was to create a maintainable and extensible monitoring framework rather than tightly coupling metric collection with output mechanisms.

A plugin-based architecture was selected because it allows new destinations (database storage, email notifications, message queues, dashboards, etc.) to be added without modifying the monitoring service. Similarly, operating-system-specific metric collection was isolated behind the `IMetricsCollector` interface so that each platform can implement its own resource collection logic independently.

The monitoring service acts as the orchestration layer and remains unaware of how metrics are collected or where they are sent. This separation of concerns improves readability, maintainability, and unit testability.

---

## Challenges Encountered

### Cross-Platform Resource Collection

Each operating system exposes CPU, memory, and disk information differently.

To address this:

* A factory was introduced to select collectors at runtime.
* macOS implementation was completed using system commands.
* Linux and Windows collectors were left as placeholders for future implementation.

### Plugin Failure Isolation

A failure in one plugin should not stop monitoring.

To solve this:

* Plugin initialization errors are handled individually.
* Plugin execution failures are caught and logged.
* Remaining plugins continue to function normally.

### Graceful Shutdown

The application supports clean shutdown by:

* Stopping the monitoring timer.
* Flushing file streams.
* Disposing HTTP clients.
* Releasing resources safely.

---

## Corner Cases Considered

* Null configuration values.
* Missing configuration sections.
* Plugin initialization failures.
* Plugin runtime exceptions.
* Multiple calls to StartMonitoring().
* Multiple calls to StopMonitoring().
* HTTP timeouts and API failures.
* Invalid API endpoint configuration.
* File system directory not existing.
* Collector failures during metric gathering.

---

## Limitations

### Current Platform Support

* macOS implementation is functional.
* Linux collector is currently a placeholder.
* Windows collector is currently a placeholder.

### Metric Accuracy

CPU values rely on operating-system command output and may vary slightly depending on system load and command execution timing.

### Timer-Based Scheduling

The application uses a timer-based polling mechanism. Extremely short intervals may lead to overlapping executions if metric collection becomes slow.

### Synchronous Plugin Execution

Plugins currently execute sequentially. A slow plugin can delay the next collection cycle.

---

## Testing

Unit tests have been implemented in the test project to validate:

* Monitoring service behavior.
* Plugin registration.
* Start/Stop lifecycle management.
* Metrics collection workflow.
* Plugin notification behavior.

Additional details are available in the test project source code.

---

## Demo Steps

1. Build the solution.
2. Run the application.
3. Verify console output displays collected metrics.
4. Verify log files are created inside the configured log directory.
5. Verify REST API requests are sent to the configured endpoint.
6. Stop the application using Ctrl+C.
7. Verify graceful shutdown messages are displayed.

---

## Author

Naveen Saroy

Software Engineer | C# | .NET | Backend Development
