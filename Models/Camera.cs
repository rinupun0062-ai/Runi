namespace IoTDeviceMonitor.Models;

public class Camera : Device
{
    public Camera(int id, string name, string ipAddress) : base(id, name, ipAddress)
    {
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public override string Category => "Camera";
}