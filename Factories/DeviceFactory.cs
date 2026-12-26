using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Factories;

// Factory pattern: all device objects are created in this one place
public static class DeviceFactory
{
    public static Device Create(DeviceType type, int id, string name, string ipAddress) => type switch
    {
        DeviceType.Router => new Router(id, name, ipAddress),
        DeviceType.Sensor => new Sensor(id, name, ipAddress),
        DeviceType.Camera => new Camera(id, name, ipAddress),
        _ => throw new ArgumentException("Unknown device type.")
    };
}