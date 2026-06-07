using System.Diagnostics;
using ScoutMonitor.Interfaces;
using ScoutMonitor.Shared;

namespace ScoutMonitor.Infrastructure;

public class MacOSMetricsCollector : IMetricsCollector
{
    private double _previousCpuUsage = 0;

    public SystemMetrics CollectMetrics()
    {
        try
        {
            var cpuUsage = GetCpuUsage();
            var (ramUsedMb, ramTotalMb) = GetMemoryUsage();
            var (diskUsedMb, diskTotalMb) = GetDiskUsage();

            return new SystemMetrics
            {
                CpuUsagePercentage = cpuUsage,
                RamUsageMb = ramUsedMb,
                RamTotalMb = ramTotalMb,
                DiskUsageMb = diskUsedMb,
                DiskTotalMb = diskTotalMb
            };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting mac OS resource data: {ex.Message}");
            return new SystemMetrics();
        }
    }

    private double GetCpuUsage()
    {
        try
        {
            var output = ExecuteCommand("top", "-l 1 | head -5");

            var cpuLine = output.Split('\n').FirstOrDefault(line => line.Contains("CPU usage:"));

            if(cpuLine == null)
            return _previousCpuUsage;

            if(cpuLine.Contains("CPU usage:"))
            {
                var sections = cpuLine.Split(',');
                foreach(var section in sections)
                {
                    if(section.Contains("idle"))
                    {
                        var idleText = section.Replace("% idle", "").Trim();
                        if(double.TryParse(idleText, out var idle))
                        {
                            var cpuUsage = 100.0 - idle;
                            _previousCpuUsage = cpuUsage;

                            return cpuUsage;
                        }
                    }
                }
            }

            return _previousCpuUsage;
        }

        catch (Exception ex)
        {
            Console.WriteLine($"Error getting mac OS CPU usage: {ex.Message}");
            return _previousCpuUsage;
        }
    }

    private (long usedMb, long totalMb) GetMemoryUsage()
    {
        try
        {
            var totalBytesOutput = ExecuteCommand("sysctl", "hw.memsize");
            long totalMb = 0;

            if(totalBytesOutput.Contains("hw.memsize:"))
            {
                var parts = totalBytesOutput.Split(':');
                if(parts.Length > 1 && long.TryParse(parts[1].Trim(), out var totalBytes))
                {
                    totalMb = totalBytes / (1024 * 1024);
                }
            }

            var vmStatOutput = ExecuteCommand("vm_stat", "");
            var freeMb = 0L;

            var freeLine = vmStatOutput.Split('\n').FirstOrDefault(line => line.Contains("Pages free:"));

            if(freeLine != null)
            {
                var parts = freeLine.Split(':');
                if(parts.Length > 1)
                {
                    var freePagesStr = parts[1].Trim().TrimEnd('.');
                    if(long.TryParse(freePagesStr, out var freePages))
                    {
                        freeMb = (freePages * 4096) / (1024 * 1024);
                    }
                }
            }

            var usedMb = totalMb - freeMb;
            return (usedMb, totalMb);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting mac OS RAM usage: {ex.Message}");
            return (0, 0);
        }
    }

    private (long usedMb, long totalMb) GetDiskUsage()
    {
        try
        {
            var output = ExecuteCommand("df", "-k /");

            var lines = output.Split('\n');
            if(lines.Length < 2)
            return (0, 0);

            var parts = lines[1].Split(new char[] {' '}, StringSplitOptions.RemoveEmptyEntries);

            if(parts.Length >= 3)
            {
                if (long.TryParse(parts[1], out var totalKb) &&
                        long.TryParse(parts[2], out var usedKb))
                    {
                        var totalMb = totalKb / 1024;
                        var usedMb = usedKb / 1024;
                        return (usedMb, totalMb);
                    }
            }

            return (0, 0);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error getting mac OS disk usage: {ex.Message}");
            return (0, 0);
        }
    }

    private string ExecuteCommand(string command, string arguments)
    {
        try
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = "/bin/bash",
                Arguments = $"-c \"{command} {arguments}\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = Process.Start(processInfo))
        {
            // Wait for the command to complete (timeout after 5 seconds)
            if (process != null && process.WaitForExit(5000))
            {
                // Read all output from the command
                var output = process.StandardOutput.ReadToEnd();
                return output;
            }
        }

        return string.Empty;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error executing command '{command} {arguments}': {ex.Message}");
            return string.Empty;
        }
    }
}