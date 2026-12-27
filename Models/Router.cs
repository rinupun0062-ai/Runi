namespace IoTDeviceMonitor.Models;

public class Router : Device
{
    public Router(int id, string name, string ipAddress) : base(id, name, ipAddress)
    {
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public override string Category => "Router";
}