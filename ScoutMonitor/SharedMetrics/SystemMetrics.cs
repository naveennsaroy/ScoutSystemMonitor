namespace ScoutMonitor.Shared;
public class SystemMetrics
{
    public double CpuUsagePercentage { get; set; }
    public long RamUsageMb { get; set; }
    public long RamTotalMb { get; set; }
    public long DiskUsageMb { get; set; }
    public long DiskTotalMb { get; set; }

    public override string ToString()
    {
        var ramPercentage = RamTotalMb > 0 ? (double)RamUsageMb / RamTotalMb * 100 : 0;
        var diskPercentage = DiskTotalMb > 0 ? (double)DiskUsageMb / DiskTotalMb * 100 : 0;

        return $"cpu: {CpuUsagePercentage:F1}% | " + $"ram_used: {RamUsageMb}/{RamTotalMb} MB ({ramPercentage:F1}%) | " + $"disk_used: {DiskUsageMb}/{DiskTotalMb} MB ({diskPercentage:F1}%)";
    }
}