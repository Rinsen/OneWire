using System;
using System.Threading.Tasks;
using Xunit;

namespace Rinsen.IoT.OneWire.Tests
{
    public class DS18B20Tests
    {
        // Scratchpad layout: [LSB, MSB, Th, Tl, Config, Reserved, Reserved, Reserved, CRC]
        private static byte[] MakeValidScratchpad(byte lsb, byte msb)
        {
            var scratchpad = new byte[] { lsb, msb, 0x00, 0xFF, 0x00, 0x00, 0x00, 0x00, 0x00 };
            var crc = (byte)0;
            for (int i = 0; i < 8; i++)
            {
                crc = DS2482Channel.CalculateGlobalCrc8(scratchpad[i], crc);
            }

            scratchpad[8] = crc;
            return scratchpad;
        }

        [Fact]
        public void TemperatureConversions()
        {
            var ds18b20 = new DS18B20();

            Assert.Equal(125, ds18b20.GetTemp_Read(0x07, 0xD0));
            Assert.Equal(85, ds18b20.GetTemp_Read(0x05, 0x50));
            Assert.Equal(25.0625, ds18b20.GetTemp_Read(0x01, 0x91));
            Assert.Equal(10.125, ds18b20.GetTemp_Read(0x00, 0xA2));
            Assert.Equal(0.5, ds18b20.GetTemp_Read(0x00, 0x08));
            Assert.Equal(0, ds18b20.GetTemp_Read(0x00, 0x00));
            Assert.Equal(-0.5, ds18b20.GetTemp_Read(0xFF, 0xF8));
            Assert.Equal(-10.125, ds18b20.GetTemp_Read(0xFF, 0x5E));
            Assert.Equal(-25.0625, ds18b20.GetTemp_Read(0xFE, 0x6F));
            Assert.Equal(-55, ds18b20.GetTemp_Read(0xFC, 0x90));
        }

        [Fact]
        public void GetTemperature_ReadsScratchpadAndDecodes()
        {
            // 0x07D0 raw = 2000, / 16 = 125 degrees.
            var master = new ScriptedOneWireMaster(MakeValidScratchpad(lsb: 0xD0, msb: 0x07));
            var ds18b20 = new DS18B20 { ConversionDelay = TimeSpan.Zero };
            ds18b20.Initialize(master, new byte[] { 0x28, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 });

            Assert.Equal(125, ds18b20.GetTemperature());
        }

        [Fact]
        public async Task GetTemperature_ConcurrentCalls_AreSerializedAndSucceed()
        {
            // The bus gate must serialize concurrent transactions; without it the scripted
            // master's non-atomic read index would corrupt the results.
            var master = new ScriptedOneWireMaster(MakeValidScratchpad(lsb: 0xD0, msb: 0x07));
            var ds18b20 = new DS18B20 { ConversionDelay = TimeSpan.Zero };
            ds18b20.Initialize(master, new byte[] { 0x28, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 });

            const int count = 5;
            var tasks = new Task<double>[count];
            for (int i = 0; i < count; i++)
            {
                tasks[i] = ds18b20.GetTemperatureAsync();
            }

            var results = await Task.WhenAll(tasks);

            foreach (var result in results)
            {
                Assert.Equal(125, result);
            }
        }
    }
}
