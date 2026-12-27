namespace IoTDeviceMonitor.Models;

public class Sensor : Device
{
    public Sensor(int id, string name, string ipAddress) : base(id, name, ipAddress)
    {
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public override string Category => "Sensor";
}