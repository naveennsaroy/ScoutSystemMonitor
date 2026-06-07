using System.Runtime.InteropServices;
using ScoutMonitor.Infrastructure;
using ScoutMonitor.Interfaces;

namespace ScoutMonitor.Factory;

public static class MetricsCollectorFactory
{
    public static IMetricsCollector CreateCollector()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return new WindowsMetricsCollector();
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return new LinuxMetricsCollector();
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return new MacOSMetricsCollector();
        }
        else
        {
            throw new PlatformNotSupportedException("Unsupported operating system platform.");
        }
    }
}