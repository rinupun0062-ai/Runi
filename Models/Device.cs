using System.Diagnostics.Metrics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json.Serialization;

namespace IoTDeviceMonitor.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(Router), "router")]
[JsonDerivedType(typeof(Sensor), "sensor")]
[JsonDerivedType(typeof(Camera), "camera")]
public abstract class Device
{
    // Validates input so an invalid device can never be created
    protected Device(int id, string name, string ipAddress)
    {
        if (id <= 0)
            throw new ArgumentException("ID must be a positive number.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.");
        if (!IsValidIp(ipAddress))
            throw new ArgumentException("Invalid IP address.");

        Id = id;
        Name = name.Trim();
        IpAddress = IPAddress.Parse(ipAddress.Trim()).ToString();
        Status = DeviceStatus.Offline;
        LastUpdated = DateTime.Now;
    }

    public int Id { get; }
    public string Name { get; }
    public string IpAddress { get; }

    [JsonInclude]
    public DeviceStatus Status { get; private set; }

    [JsonInclude]
    public DateTime LastUpdated { get; private set; }

    [JsonIgnore]
    public abstract string Category { get; }

    public void ChangeStatus(DeviceStatus status)
    {
        Status = status;
        LastUpdated = DateTime.Now;
    }

    public override string ToString() =>
        $"{Id,-6}{Name,-20}{IpAddress,-18}{Category,-10}{Status,-13}{LastUpdated:yyyy-MM-dd HH:mm}";

    // IPv4 must have four parts, because TryParse also accepts values like "1"
    private static bool IsValidIp(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || !IPAddress.TryParse(value.Trim(), out var address))
            return false;

        return address.AddressFamily == AddressFamily.InterNetworkV6
            || value.Trim().Split('.').Length == 4;
    }
}