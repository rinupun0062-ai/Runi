using IoTDeviceMonitor.Models;

namespace IoTDeviceMonitor.Sorting;

public static class DeviceSorter
{
    // Takes one device at a time and moves it left into its correct place
    public static List<Device> InsertionSort(List<Device> devices, SortField field)
    {
        var result = new List<Device>(devices);

        for (int i = 1; i < result.Count; i++)
        {
            var current = result[i];
            int j = i - 1;

            while (j >= 0 && Compare(result[j], current, field) > 0)
            {
                result[j + 1] = result[j];
                j--;
            }

            result[j + 1] = current;
        }

        return result;
    }

    // Uses C#'s own sort so the two results can be compared
    public static List<Device> BuiltInSort(List<Device> devices, SortField field)
    {
        var result = new List<Device>(devices);
        result.Sort((a, b) => Compare(a, b, field));
        return result;
    }

    private static int Compare(Device a, Device b, SortField field)
    {
        int order = field == SortField.Name
            ? string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase)
            : a.Status.CompareTo(b.Status);

        // Devices that are equal stay in ID order
        return order != 0 ? order : a.Id.CompareTo(b.Id);
    }
}