using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

var folder = Path.Combine(AppContext.BaseDirectory, "data");
var logger = new FileLogger(Path.Combine(folder, "log.txt"));
var repository = new JsonDeviceRepository(Path.Combine(folder, "devices.json"));
logger.Log("Application started.");

var devices = new List<Device>();

try
{
    devices = repository.Load();
    logger.Log($"Loaded {devices.Count} devices.");
}
catch (InvalidDataException ex)
{
    logger.Log(ex.Message);
    Console.WriteLine(ex.Message);
}

if (devices.Count == 0)
{
    devices.Add(DeviceFactory.Create(DeviceType.Router, 1, "Core Router", "192.168.1.1"));
    devices.Add(DeviceFactory.Create(DeviceType.Sensor, 2, "Temp Sensor", "192.168.1.20"));
    devices.Add(DeviceFactory.Create(DeviceType.Camera, 3, "Gate Camera", "192.168.1.30"));
    devices[0].ChangeStatus(DeviceStatus.Online);
    repository.Save(devices);
    logger.Log("Sample devices saved.");
}

devices.ForEach(Console.WriteLine);