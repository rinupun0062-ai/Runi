using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Sorting;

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

Console.WriteLine("Insertion sort by name:");
DeviceSorter.InsertionSort(manager.GetAll(), SortField.Name).ForEach(Console.WriteLine);

Console.WriteLine();
Console.WriteLine("Built-in sort by name:");
DeviceSorter.BuiltInSort(manager.GetAll(), SortField.Name).ForEach(Console.WriteLine);

Console.WriteLine();
Console.WriteLine("Insertion sort by status:");
DeviceSorter.InsertionSort(manager.GetAll(), SortField.Status).ForEach(Console.WriteLine);
