namespace IoTDeviceMonitor.Models;

public class Router : Device
{
    public Router(int id, string name, string ipAddress) : base(id, name, ipAddress)
    {
    }

    public override string Category => "Router";
}