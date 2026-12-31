using IoTDeviceMonitor.Factories;
using IoTDeviceMonitor.Models;
using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.Sorting;

namespace IoTDeviceMonitor.UI;

public class ConsoleMenu
{
    private readonly DeviceManager _manager;
    private readonly ReportExporter _exporter;

    public ConsoleMenu(DeviceManager manager, ReportExporter exporter)
    {
        _manager = manager;
        _exporter = exporter;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== IoT Device Monitor ===");
            Console.WriteLine("1. Add device");
            Console.WriteLine("2. View devices");
            Console.WriteLine("3. Update status");
            Console.WriteLine("4. Search by ID");
            Console.WriteLine("5. Sort devices");
            Console.WriteLine("6. Export report");
            Console.WriteLine("0. Exit");

            try
            {
                switch (ReadNumber("Choose", 0, 6))
                {
                    case 1: AddDevice(); break;
                    case 2: Show(_manager.GetAll()); break;
                    case 3: UpdateStatus(); break;
                    case 4: Search(); break;
                    case 5: Sort(); break;
                    case 6: ExportReport(); break;
                    case 0: return;
                }
            }
            catch (EndOfStreamException)
            {
                return;
            }
            // Show a message and go back to the menu instead of crashing
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException
                or KeyNotFoundException or IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private void AddDevice()
    {
        var type = (DeviceType)ReadNumber("Type (1 Router, 2 Sensor, 3 Camera)", 1, 3);
        int id = ReadNumber("ID", 1, int.MaxValue);
        string name = ReadText("Name");
        string ip = ReadText("IP address");

        _manager.Add(DeviceFactory.Create(type, id, name, ip));
        Console.WriteLine("Device added.");
    }

    private void UpdateStatus()
    {
        int id = ReadNumber("ID", 1, int.MaxValue);
        int choice = ReadNumber("Status (1 Online, 2 Offline, 3 Maintenance)", 1, 3);

        _manager.UpdateStatus(id, (DeviceStatus)(choice - 1));
        Console.WriteLine("Status updated.");
    }

    private void Search()
    {
        var device = _manager.BinarySearch(ReadNumber("ID", 1, int.MaxValue));
        Console.WriteLine(device?.ToString() ?? "Device not found.");
    }

    private void Sort()
    {
        var field = ReadNumber("Sort by (1 Name, 2 Status)", 1, 2) == 1 ? SortField.Name : SortField.Status;
        int method = ReadNumber("Method (1 Insertion sort, 2 Built-in sort)", 1, 2);

        var devices = _manager.GetAll();
        Show(method == 1
            ? DeviceSorter.InsertionSort(devices, field)
            : DeviceSorter.BuiltInSort(devices, field));
    }

    private void ExportReport()
    {
        var path = _exporter.Export(_manager.GetAll());
        Console.WriteLine($"Report saved to {path}");
    }

    private static void Show(List<Device> devices)
    {
        if (devices.Count == 0)
            Console.WriteLine("No devices found.");
        else
            devices.ForEach(Console.WriteLine);
    }

    private static string ReadText(string prompt)
    {
        Console.Write($"{prompt}: ");
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    // Keeps asking until the user types a number in the allowed range
    private static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            if (int.TryParse(ReadText(prompt), out int value) && value >= min && value <= max)
                return value;

            Console.WriteLine($"Enter a number from {min} to {max}.");
        }
    }
}