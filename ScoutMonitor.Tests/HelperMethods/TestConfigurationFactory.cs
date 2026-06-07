using Microsoft.Extensions.Configuration;

namespace ScoutMonitor.Tests.Helpers;

public static class TestConfigurationFactory
{
    public static IConfiguration Create()
    {
        var settings = new Dictionary<string, string?>
        {
            ["AppSettings:MonitoringIntervalSeconds"] = "1"
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }
}