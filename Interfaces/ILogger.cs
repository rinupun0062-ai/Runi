namespace IoTDeviceMonitor.Interfaces;

// Any logger used by the app must provide this method
public interface ILogger
{
    void Log(string message);
}