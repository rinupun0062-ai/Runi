using IoTDeviceMonitor.Services;
using IoTDeviceMonitor.UI;

var folder = Path.Combine(AppContext.BaseDirectory, "data");
var logger = new FileLogger(Path.Combine(folder, "log.txt"));
var repository = new JsonDeviceRepository(Path.Combine(folder, "devices.json"));
var manager = new DeviceManager(repository, logger);

logger.Log("Application started.");

try
{
    manager.Load();
}
catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
{
    logger.Log(ex.Message);
    Console.WriteLine(ex.Message);
}

var exporter = new ReportExporter(folder, logger);

new ConsoleMenu(manager, exporter).Run();
logger.Log("Application closed.");