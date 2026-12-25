using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;

var logger = new FileLogger(Path.Combine(AppContext.BaseDirectory, "data", "log.txt"));
logger.Log("Application started.");

var devices = new List<Device>
{
    new Router(1, "Core Router", "192.168.1.1"),
    new Sensor(2, "Temp Sensor", "192.168.1.20"),
    new Camera(3, "Gate Camera", "192.168.1.30")
};

devices[0].ChangeStatus(DeviceStatus.Online);
logger.Log("Router 1 is now Online.");

devices.ForEach(Console.WriteLine);