using Rinsen.IoT.OneWire;
using System;
using System.Threading.Tasks;

var ds2482DeviceFactory = new DS2482DeviceFactory();

using var ds2482_800 = ds2482DeviceFactory.CreateDS2482_800(false, false, false);
using var ds2482_100 = ds2482DeviceFactory.CreateDS2482_100(true, true);

while (true)
{
    foreach (var device in ds2482_800.GetDevices<DS18S20>())
    {
        Console.WriteLine($"DS2482-800, DS18S20 result {await device.GetTemperatureAsync()}");

        // Insert code to log result in some way
    }

    foreach (var device in ds2482_800.GetDevices<DS18B20>())
    {
        Console.WriteLine($"DS2482-800, DS18B20 result {await device.GetTemperatureAsync()}");

        // Insert code to log result in some way
    }

    foreach (var device in ds2482_100.GetDevices<DS18S20>())
    {
        Console.WriteLine($"DS2482-100, DS18S20 result {await device.GetTemperatureAsync()}");

        // Insert code to log result in some way
    }

    foreach (var device in ds2482_100.GetDevices<DS18B20>())
    {
        Console.WriteLine($"DS2482-100, DS18B20 result {await device.GetTemperatureAsync()}");

        // Insert code to log result in some way
    }

    await Task.Delay(5000);
}
