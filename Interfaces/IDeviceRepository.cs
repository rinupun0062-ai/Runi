using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Interfaces;

public interface IDeviceRepository
{
    List<Device> Load();
    void Save(List<Device> devices);
}