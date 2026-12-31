using System.Text;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

public class ReportExporter
{
    private readonly string _folder;
    private readonly ILogger _logger;

    public ReportExporter(string folder, ILogger logger)
    {
        _folder = folder;
        _logger = logger;
    }

    public string Export(List<Device> devices)
    {
        var report = new StringBuilder();
        report.AppendLine("IoT DEVICE HEALTH REPORT");
        report.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
        report.AppendLine($"Total devices: {devices.Count}");

        // Count how many devices are in each status
        foreach (var status in Enum.GetValues<DeviceStatus>())
            report.AppendLine($"{status}: {devices.Count(d => d.Status == status)}");

        // Avoid dividing by zero when there are no devices
        double online = devices.Count == 0
            ? 0
            : devices.Count(d => d.Status == DeviceStatus.Online) * 100.0 / devices.Count;
        report.AppendLine($"Online percentage: {online:F1}%");
        report.AppendLine();

        foreach (var device in devices)
            report.AppendLine(device.ToString());

        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, "health-report.txt");
        File.WriteAllText(path, report.ToString());
        _logger.Log("Health report exported.");
        return path;
    }
}