One Wire in .NET C# for Raspberry Pi
=========================
via DS2482-100 or DS2482-800 on Linux on Raspberry Pi

Built on top of System.Device.Gpio targeting .NET 11

This is made possible by the awesome work done by the ".NET IoT Libraries" project https://github.com/dotnet/iot/

Introduction
------------

A powerful library for a simple and easy to use API when communicating with One Wire devices via I2C on Raspberry Pi.

    using (var ds2482_800 = ds2482DeviceFactory.CreateDS2482_800(false, false, false))
    using (var ds2482_100 = ds2482DeviceFactory.CreateDS2482_100(true, true))
    {
        while (true)
        {
            foreach (var device in ds2482_800.GetDevices<DS18S20>())
            {
                var result = await device.GetTemperatureAsync();
                Console.WriteLine($"DS2482-800, DS18S20 result {result}");
                // Insert code to log result in some way
            }

            foreach (var device in ds2482_800.GetDevices<DS18B20>())
            {
                var result = await device.GetTemperatureAsync();
                Console.WriteLine($"DS2482-800, DS18B20 result {result}");

                // Insert code to log result in some way
            }

            foreach (var device in ds2482_100.GetDevices<DS18S20>())
            {
                var result = await device.GetTemperatureAsync();
                Console.WriteLine($"DS2482-100, DS18S20 result {result}");

                // Insert code to log result in some way
            }

            foreach (var device in ds2482_100.GetDevices<DS18B20>())
            {
                var result = await device.GetTemperatureAsync();
                Console.WriteLine($"DS2482-100, DS18B20 result {result}");

                // Insert code to log result in some way
            }

            foreach (Rinsen.IoT.OneWire.MAX31850 device in ds2482_100.GetDevices<Rinsen.IoT.OneWire.MAX31850>())
            {
                MAX31850.TemperatureConversionResult tcr = device.GetTemperature();
                Console.WriteLine("DS2482-100, MAX31850 :");
                Console.WriteLine(tcr.TemperatureConversionResultNarrative);

                // Insert code to log result in some way
            }

            await Task.Delay(5000);
        }
    }

And thats all you need to get started with measuring temperatures with a DS18B20 or MAX31850 from .NET and C# on Raspberry Pi.

Sample
------
The sample in `sample/OneWire` is a standard console application that can run directly on the Raspberry Pi or in a Linux container.

Build and run in a Linux container on the Raspberry Pi (arm64):

    docker buildx build --platform linux/arm64 -f sample/OneWire/Dockerfile -t onewire .
    docker run --rm -it --device /dev/i2c-1 onewire

Adjust `--device /dev/i2c-1` to the I2C bus the DS2482 is connected to on your Raspberry Pi.

I2C Bus
-------
CreateDS2482_100(int busId, bool ad0, bool ad1) allows the I2C bus to be selected in the case you are either not using the default I2C bus 1, or your project has multiple I2C busses.

I2C Address
-----------

Multiple DS2482-100 and DS2482-800 are supported at the same time on the same bus, the bus control flags are exposed via IDS2482DeviceFactory CreateDS2482_100(bool ad0, bool ad1) and CreateDS2482_800(bool ad0, bool ad1, bool ad2). 
True/False is the same as high/low on the AD0, AD1 and AD2 pins on the devices.

If the address is wrong or the device is connected in a bad way there will be a DS2482100DeviceNotFoundException thrown that will indicate that there is no connection to the DS2482 device but it does not know if it is related to addressing problems or physical connection problems, or i there is no device connected at all.

Built in One Wire Device Support
---------------------------------
## Today:
1. DS18B20
2. DS18S20
3. MAX31850

## Extend with your own device

    ds2482.AddDeviceType<MyDeviceType>(0x01);

Add the type and its one wire family code to the DS2482 device, if there is no matching family code when new devices are discovered they will be created as an UndefinedOneWireDevice.

The provided type also has to implement the IOneWireDevice interface.

    public interface IOneWireDevice
    {
        byte[] OneWireAddress { get; }

        void Initialize(OneWireMaster oneWireMaster, byte[] oneWireAddress);
    }

For more information on how this works check the DS18B20 implementation.
