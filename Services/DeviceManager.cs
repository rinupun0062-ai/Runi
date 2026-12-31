using IoTDeviceMonitor.Interfaces;
using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Services;

public class DeviceManager
{
    private readonly IDeviceRepository _repository;
    private readonly ILogger _logger;
    private readonly List<Device> _devices = new();

    public DeviceManager(IDeviceRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public void Load()
    {
        _devices.Clear();

        foreach (var device in _repository.Load())
        {
            if (IsDuplicate(device))
                _logger.Log($"Skipped duplicate device with ID {device.Id}.");
            else
                Insert(device);
        }

        _logger.Log($"Loaded {_devices.Count} devices.");
    }

    public void Add(Device device)
    {
        if (IsDuplicate(device))
            throw new InvalidOperationException("A device with this ID or IP address already exists.");

        Insert(device);
        try
        {
            _repository.Save(_devices);
        }
        catch
        {
          
            _devices.Remove(device);
            throw;
        }
        _logger.Log($"Added device {device.Id} ({device.Name}).");
    }

    public void UpdateStatus(int id, DeviceStatus status)
    {
        var device = BinarySearch(id) ?? throw new KeyNotFoundException("Device not found.");
        device.ChangeStatus(status);
        _repository.Save(_devices);
        _logger.Log($"Device {id} is now {status}.");
    }

    // Binary search works because the list is always kept in ID order
    public Device? BinarySearch(int id)
    {
        int low = 0;
        int high = _devices.Count - 1;

        while (low <= high)
        {
            int middle = low + (high - low) / 2;

            if (_devices[middle].Id == id)
                return _devices[middle];

            if (_devices[middle].Id < id)
                low = middle + 1;
            else
                high = middle - 1;
        }

        return null;
    }

    // Returns a copy so other classes cannot change the real list
    public List<Device> GetAll() => new(_devices);

    private bool IsDuplicate(Device device) =>
        BinarySearch(device.Id) != null || _devices.Any(d => d.IpAddress == device.IpAddress);

    private void Insert(Device device)
    {
        _devices.Add(device);
        _devices.Sort((a, b) => a.Id.CompareTo(b.Id));
    }
}