using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

var folder = Path.Combine(AppContext.BaseDirectory, "data");
var logger = new FileLogger(Path.Combine(folder, "log.txt"));
var repository = new JsonDeviceRepository(Path.Combine(folder, "devices.json"));
var manager = new DeviceManager(repository, logger);

try
{
    manager.Load();
}
catch (InvalidDataException ex)
{
    logger.Log(ex.Message);
    Console.WriteLine(ex.Message);
}

if (manager.GetAll().Count == 0)
{
    manager.Add(DeviceFactory.Create(DeviceType.Camera, 3, "Gate Camera", "192.168.1.30"));
    manager.Add(DeviceFactory.Create(DeviceType.Router, 1, "Core Router", "192.168.1.1"));
    manager.Add(DeviceFactory.Create(DeviceType.Sensor, 2, "Temp Sensor", "192.168.1.20"));
}

manager.UpdateStatus(1, DeviceStatus.Online);
manager.GetAll().ForEach(Console.WriteLine);

Console.WriteLine();
Console.WriteLine("Searching for ID 2:");
Console.WriteLine(manager.BinarySearch(2)?.ToString() ?? "Not found");

Console.WriteLine();
Console.WriteLine("Adding a duplicate:");
try
{
    manager.Add(DeviceFactory.Create(DeviceType.Router, 1, "Copy Router", "192.168.1.99"));
}
catch (InvalidOperationException ex)
{
    logger.Log(ex.Message);
    Console.WriteLine(ex.Message);
}