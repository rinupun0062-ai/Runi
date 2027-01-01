## Features
- Add devices, rejecting duplicate IDs and IP addresses
- Update device status
- Search by ID using binary search
- Sort by name or status using insertion sort
- Export a health report
- Save data as JSON and write logs to a TXT file

## Design choices
- **Inheritance:** Router, Sensor and Camera share the abstract Device class.
- **Factory pattern:** DeviceFactory creates all devices in one place.
- **Repository pattern:** IDeviceRepository keeps storage separate from the logic.
- **Interfaces:** ILogger allows the logger to be replaced.
- **Binary search:** fast, and works because the list is kept in ID order.
- **Insertion sort:** simple and suitable for small lists. A built-in sort
  method is also included for comparison.
- **Error handling:** bad input shows a message, and a damaged data file is
  backed up before the app continues.