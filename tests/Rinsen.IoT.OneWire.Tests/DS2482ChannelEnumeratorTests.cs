using Xunit;

namespace Rinsen.IoT.OneWire.Tests
{
    public class DS2482ChannelEnumeratorTests
    {
        /// <summary>
        /// Build a ROM with a valid Maxim/Dallas CRC8 (the search algorithm only accepts a
        /// ROM whose accumulated CRC is zero).
        /// </summary>
        private static byte[] MakeValidRom()
        {
            var rom = new byte[] { 0x28, 0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC, 0x00 };
            var crc = (byte)0;
            for (int i = 0; i < 7; i++)
            {
                crc = DS2482Channel.CalculateGlobalCrc8(rom[i], crc);
            }

            rom[7] = crc;
            return rom;
        }

        [Fact]
        public void MoveNext_FindsConnectedDevice()
        {
            var rom = MakeValidRom();
            var master = new SingleDeviceSearchMaster(rom);
            var enumerator = new DS2482ChannelEnumerator(master);

            Assert.True(enumerator.MoveNext());
            Assert.Equal(rom, enumerator.Current);

            // A single device on the bus ends the search on the next call.
            Assert.False(enumerator.MoveNext());
        }

        [Fact]
        public void Current_IsADefensiveCopy()
        {
            // Regression: MoveNext used to copy into a single shared Current array, so a
            // reference captured from an earlier MoveNext could be clobbered. Current must
            // be an independent copy of the found ROM.
            var rom = MakeValidRom();
            var master = new SingleDeviceSearchMaster(rom);
            var enumerator = new DS2482ChannelEnumerator(master);

            Assert.True(enumerator.MoveNext());
            var current = enumerator.Current;
            Assert.Equal(rom, current);

            // Mutating the returned array must not corrupt the enumerator's internal search state.
            current[0] ^= 0xFF;

            // The enumerator still finds and verifies the same device it found before.
            Assert.True(enumerator.OneWireVerify());
        }
    }
}
