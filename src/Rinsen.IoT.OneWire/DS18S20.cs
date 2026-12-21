using System.Threading.Tasks;

namespace Rinsen.IoT.OneWire
{
    public class DS18S20 : DS18B20
    {
        
        public double GetExtendedTemperature()
        {
            return GetExtendedTemperatureAsync().GetAwaiter().GetResult();
        }

        public async Task<double> GetExtendedTemperatureAsync()
        {
            byte[] scratchpad = await GetTemperatureScratchpadAsync().ConfigureAwait(false);
            var temp_read = GetTemp_Read(scratchpad[Scratchpad.TemperatureMSB], scratchpad[Scratchpad.TemperatureLSB]);

            return temp_read - 0.25 + (((double)scratchpad[Scratchpad.CountPerC] - scratchpad[Scratchpad.CountRemain]) / scratchpad[Scratchpad.CountPerC]);
        }

        internal override double GetTemp_Read(byte msb, byte lsb)
        {
            double temp_read;
            var rawTemperature = lsb;
            var negativeSign = msb > 0;
            var decimalPart = rawTemperature.GetBit(0);
            var temperature = (int)rawTemperature;
            temperature &= ~(1 << 0);
            temperature = temperature >> 1;
            if (decimalPart)
            {
                temp_read = temperature + 0.5;
            }
            else
            {
                temp_read = temperature;
            }

            if (negativeSign)
            {
                temp_read = temp_read * -1;
            }

            return temp_read;
        }


        class Scratchpad
        {
            public const int TemperatureLSB = 0;

            public const int TemperatureMSB = 1;

            public const int ThRegisterOrUserByte1 = 2;

            public const int TlRegisterOrUserByte2 = 3;

            public const int Reserved = 4;

            public const int Reserved2 = 5;

            public const int CountRemain = 6;

            public const int CountPerC = 7;

            public const int CRC = 8;

        }
    }
}
