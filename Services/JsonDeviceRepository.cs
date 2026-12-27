using System.Text.Json;
using System.Text.Json.Serialization;
using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

public class JsonDeviceRepository : IDeviceRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _path;

    public JsonDeviceRepository(string path)
    {
        _path = path;
    }

    public List<Device> Load()
    {
        // A missing file is normal on the first run
        if (!File.Exists(_path))
            return new List<Device>();

        try
        {
            var devices = JsonSerializer.Deserialize<List<Device>>(File.ReadAllText(_path), Options);
            return devices?.Where(d => d is not null).ToList() ?? new List<Device>();
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NotSupportedException)
        {
            // Keep a copy of the damaged file so the data is not lost
            File.Copy(_path, _path + ".bak", true);
            throw new InvalidDataException("Data file is damaged. A backup was saved.", ex);
        }
    }

    public void Save(List<Device> devices)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
        File.WriteAllText(_path, JsonSerializer.Serialize(devices, Options));
    }
}