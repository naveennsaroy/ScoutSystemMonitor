using System.Reflection;
using ScoutMonitor.Tests.Helpers;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Plugins.Tests;

public class FileLoggerPluginTests
{
    [Fact]
    public void Test_InitializePlugin_ShouldCreateLogFile()
    {
        var plugin = new FileLoggerPlugin();
        var configuration = TestConfigurationFactory.Create();

        plugin.Initialize(configuration);

        var field = typeof(FileLoggerPlugin)
            .GetField("_logFilePath",
                BindingFlags.NonPublic | BindingFlags.Instance);

        var path = field?.GetValue(plugin) as string;

        Assert.NotNull(path);
        Assert.True(File.Exists(path));

        plugin.Shutdown();
    }

    [Fact]
    public void Test_OnMetricsUpdateMethod_ShouldWriteMetricsToLogFile()
    {
        var plugin = new FileLoggerPlugin();
        var configuration = TestConfigurationFactory.Create();

        plugin.Initialize(configuration);

        var metrics = new SystemMetrics
        {
            CpuUsagePercentage = 50,
            RamUsageMb = 4000,
            RamTotalMb = 8000,
            DiskUsageMb = 10000,
            DiskTotalMb = 20000
        };

        plugin.OnMetricsUpdate(metrics);

        var field = typeof(FileLoggerPlugin)
            .GetField("_logFilePath",
                BindingFlags.NonPublic | BindingFlags.Instance);

        var path = field?.GetValue(plugin) as string;

        var content = File.ReadAllText(path!);

        Assert.Contains("CpuUsagePercentage", content);
        Assert.Contains("50", content);

        Assert.Contains("RamUsageMb", content);
        Assert.Contains("4000", content);

        plugin.Shutdown();
    }
}