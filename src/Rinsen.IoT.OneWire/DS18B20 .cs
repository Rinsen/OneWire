using Rinsen.IoT.OneWire.Abstractions;
using System;
using System.Threading.Tasks;

namespace Rinsen.IoT.OneWire
{
    public class DS18B20 : IOneWireDevice
    {
        private OneWireMaster _oneWireMaster;

        public byte[] OneWireAddress { get; private set; }

        public string OneWireAddressString { get { return BitConverter.ToString(OneWireAddress); } }

        /// <summary>
        /// How long to wait for the temperature conversion to complete. A 12-bit conversion
        /// takes up to 750ms, so the default is 1 second.
        /// </summary>
        internal TimeSpan ConversionDelay { get; set; } = TimeSpan.FromSeconds(1);

        public void Initialize(OneWireMaster oneWireMaster, byte[] oneWireAddress)
        {
            _oneWireMaster = oneWireMaster;
            OneWireAddress = oneWireAddress;
        }

        public double GetTemperature()
        {
            return GetTemperatureAsync().GetAwaiter().GetResult();
        }

        public async Task<double> GetTemperatureAsync()
        {
            byte[] scratchpad = await GetTemperatureScratchpadAsync().ConfigureAwait(false);

            return GetTemp_Read(scratchpad[Scratchpad.TemperatureMSB], scratchpad[Scratchpad.TemperatureLSB]);
        }
        
        internal virtual double GetTemp_Read(byte msb, byte lsb)
        {
            double temp_read = 0;
            var negative = false;

            if (msb > 0xF8)
            {
                negative = true;
                msb = (byte)~msb;
                lsb = (byte)~lsb;
                var addOne = (ushort)lsb;
                addOne |= (ushort)(msb << 8);
                addOne++;
                lsb = (byte)(addOne & 0xFFu);
                msb = (byte)((addOne >> 8) & 0xFFu);
            }
            
            if (lsb.GetBit(0))
            {
                temp_read += 0.0625; // Math.Pow(2, -4);
            }
            if (lsb.GetBit(1))
            {
                temp_read += 0.125; // Math.Pow(2, -3);
            }
            if (lsb.GetBit(2))
            {
                temp_read += 0.25; // Math.Pow(2, -2);
            }
            if (lsb.GetBit(3))
            {
                temp_read += 0.5; // Math.Pow(2, -1);
            }
            if (lsb.GetBit(4))
            {
                temp_read += 1; // Math.Pow(2, 0);
            }
            if (lsb.GetBit(5))
            {
                temp_read += 2; // Math.Pow(2, 1);
            }
            if (lsb.GetBit(6))
            {
                temp_read += 4; // Math.Pow(2, 2);
            }
            if (lsb.GetBit(7))
            {
                temp_read += 8; // Math.Pow(2, 3);
            }
            if (msb.GetBit(0))
            {
                temp_read += 16; // Math.Pow(2, 4);
            }
            if (msb.GetBit(1))
            {
                temp_read += 32; //Math.Pow(2, 5);
            }
            if (msb.GetBit(2))
            {
                temp_read += 64; // Math.Pow(2, 6);
            }

            if (negative)
            {
                temp_read = temp_read * -1;
            }

            return temp_read;
        }

        protected async Task<byte[]> GetTemperatureScratchpadAsync()
        {
            // Hold the bus gate for the whole transaction so concurrent reads do not
            // interleave their reset/match/convert/read operations.
            await _oneWireMaster.AcquireAsync().ConfigureAwait(false);

            try
            {
                ResetOneWireAndMatchDeviceRomAddress();
                await StartTemperatureConversionAsync().ConfigureAwait(false);

                ResetOneWireAndMatchDeviceRomAddress();

                return ReadScratchpad();
            }
            finally
            {
                _oneWireMaster.Release();
            }
        }

        Task StartTemperatureConversionAsync()
        {
            _oneWireMaster.WriteByte(FunctionCommand.CONVERT_T);

            return Task.Delay(ConversionDelay);
        }

        byte[] ReadScratchpad()
        {
            _oneWireMaster.WriteByte(FunctionCommand.READ_SCRATCHPAD);

            var scratchpadData = new byte[9];

            for (int i = 0; i < scratchpadData.Length; i++)
            {
                scratchpadData[i] = _oneWireMaster.ReadByte();
            }

            ValidateScratchpadCrc(scratchpadData);

            return scratchpadData;
        }

        static void ValidateScratchpadCrc(byte[] scratchpad)
        {
            // The scratchpad CRC is the Maxim/Dallas CRC8 of the preceding bytes; running
            // the CRC over all nine bytes yields zero when the data is intact.
            var crc = (byte)0;
            for (int i = 0; i < scratchpad.Length; i++)
            {
                crc = DS2482Channel.CalculateGlobalCrc8(scratchpad[i], crc);
            }

            if (crc != 0)
            {
                throw new InvalidOperationException("One Wire scratchpad CRC check failed, the read data is corrupted.");
            }
        }

        void ResetOneWireAndMatchDeviceRomAddress()
        {
            _oneWireMaster.Reset();

            _oneWireMaster.WriteByte(RomCommand.MATCH);

            foreach (var item in OneWireAddress)
            {
                _oneWireMaster.WriteByte(item);
            }
        }

        class Scratchpad
        {
            public const int TemperatureLSB = 0;

            public const int TemperatureMSB = 1;

            public const int ThRegisterOrUserByte1 = 2;

            public const int TlRegisterOrUserByte2 = 3;

            public const int ConfigurationRegister = 4;

            public const int Reserved = 5;

            public const int Reserved2 = 6;

            public const int Reserved3 = 7;

            public const int CRC = 8;

        }

        public class RomCommand
        {
            public const byte SEARCH = 0xF0;
            public const byte READ = 0x33;
            public const byte MATCH = 0x55;
            public const byte SKIP = 0xCC;
            public const byte ALARM_SEARCH = 0xEC;
        }

        public class FunctionCommand
        {
            public const byte CONVERT_T = 0x44;
            public const byte WRITE_SCRATCHPAD = 0x4E;
            public const byte READ_SCRATCHPAD = 0xBE;
            public const byte COPY_SCRATCHPAD = 0x48;
            public const byte RECALL_E = 0xB8;
            public const byte READ_POWER_SUPPLY = 0xB4;
        }
    }
}
