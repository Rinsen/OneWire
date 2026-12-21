using System;
using Xunit;

namespace Rinsen.IoT.OneWire.Tests
{
    public class DS18S20Tests
    {
        // Scratchpad layout: [LSB, MSB, Th, Tl, Reserved, Reserved, CountRemain, CountPerC, CRC]
        private static byte[] MakeScratchpad(byte lsb, byte msb, byte countRemain, byte countPerC, bool validCrc = true)
        {
            var scratchpad = new byte[] { lsb, msb, 0x00, 0xFF, 0x00, 0x00, countRemain, countPerC, 0x00 };

            if (validCrc)
            {
                var crc = (byte)0;
                for (int i = 0; i < 8; i++)
                {
                    crc = DS2482Channel.CalculateGlobalCrc8(scratchpad[i], crc);
                }

                scratchpad[8] = crc;
            }

            return scratchpad;
        }

        private static DS18S20 CreateDs18s20(byte[] scratchpad, out ScriptedOneWireMaster master)
        {
            master = new ScriptedOneWireMaster(scratchpad);
            var ds18s20 = new DS18S20 { ConversionDelay = TimeSpan.Zero };
            ds18s20.Initialize(master, new byte[] { 0x10, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 });
            return ds18s20;
        }

        [Fact]
        public void GetExtendedTemperature_CountRegisterFraction_IsNotTruncated()
        {
            // Regression: (CountPerC - CountRemain) / CountPerC used integer division,
            // so 6/8 was truncated to 0 instead of 0.75.
            var ds18s20 = CreateDs18s20(MakeScratchpad(lsb: 0x08, msb: 0x00, countRemain: 0x02, countPerC: 0x08), out var master);

            // GetTemp_Read(0x00, 0x08) = 4.0, so: 4.0 - 0.25 + (8 - 2) / 8 = 4.5
            // With the integer-division bug this was 4.0 - 0.25 + 0 = 3.75
            Assert.Equal(4.5, ds18s20.GetExtendedTemperature());

            // The temperature conversion command sequence must still be issued.
            Assert.Contains((byte)0x44, master.WrittenBytes); // CONVERT_T
            Assert.Contains((byte)0xBE, master.WrittenBytes); // READ_SCRATCHPAD
        }

        [Fact]
        public void GetExtendedTemperature_FractionalPart_IsAdded()
        {
            var ds18s20 = CreateDs18s20(MakeScratchpad(lsb: 0x10, msb: 0x00, countRemain: 0x01, countPerC: 0x04), out _);

            // GetTemp_Read(0x00, 0x10) = 8.0, so: 8.0 - 0.25 + (4 - 1) / 4 = 8.5
            Assert.Equal(8.5, ds18s20.GetExtendedTemperature());
        }

        [Fact]
        public void GetExtendedTemperature_FullCountRegister_FractionIsOne()
        {
            var ds18s20 = CreateDs18s20(MakeScratchpad(lsb: 0x08, msb: 0x00, countRemain: 0x00, countPerC: 0x08), out _);

            // GetTemp_Read(0x00, 0x08) = 4.0, so: 4.0 - 0.25 + (8 - 0) / 8 = 4.75
            Assert.Equal(4.75, ds18s20.GetExtendedTemperature());
        }

        [Fact]
        public void GetExtendedTemperature_EmptyCountRegister_FractionIsZero()
        {
            var ds18s20 = CreateDs18s20(MakeScratchpad(lsb: 0x08, msb: 0x00, countRemain: 0x08, countPerC: 0x08), out _);

            // GetTemp_Read(0x00, 0x08) = 4.0, so: 4.0 - 0.25 + (8 - 8) / 8 = 3.75
            Assert.Equal(3.75, ds18s20.GetExtendedTemperature());
        }

        [Fact]
        public void GetExtendedTemperature_InvalidCrc_Throws()
        {
            var ds18s20 = CreateDs18s20(
                MakeScratchpad(lsb: 0x08, msb: 0x00, countRemain: 0x02, countPerC: 0x08, validCrc: false), out _);

            Assert.Throws<InvalidOperationException>(() => ds18s20.GetExtendedTemperature());
        }

        [Fact]
        public void GetTemperature_InvalidCrc_Throws()
        {
            var ds18b20 = new DS18B20 { ConversionDelay = TimeSpan.Zero };
            var master = new ScriptedOneWireMaster(MakeScratchpad(lsb: 0x08, msb: 0x00, countRemain: 0x02, countPerC: 0x08, validCrc: false));
            ds18b20.Initialize(master, new byte[] { 0x28, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07 });

            Assert.Throws<InvalidOperationException>(() => ds18b20.GetTemperature());
        }
    }
}
