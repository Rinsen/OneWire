using System;
using System.Collections;
using System.Collections.Generic;
using Rinsen.IoT.OneWire.Abstractions;

namespace Rinsen.IoT.OneWire.Tests
{
    /// <summary>
    /// A <see cref="OneWireMaster"/> that answers the 1-Wire ROM search bit protocol for a
    /// single device with the given ROM. For each ROM bit (LSB first) it returns the bit and
    /// its complement, which is what <see cref="DS2482ChannelEnumerator.OneWireSearch"/> expects
    /// for a bus with a single coupled device.
    /// </summary>
    public class SingleDeviceSearchMaster : OneWireMaster
    {
        private readonly bool[] _bitResponses;
        private int _bitIndex;

        public SingleDeviceSearchMaster(byte[] rom)
        {
            var bits = new System.Collections.Generic.List<bool>();
            for (int b = 0; b < rom.Length; b++)
            {
                for (int bit = 0; bit < 8; bit++)
                {
                    var value = ((rom[b] >> bit) & 1) == 1;
                    bits.Add(value);
                    bits.Add(!value);
                }
            }

            _bitResponses = bits.ToArray();
        }

        public override bool Reset()
        {
            // A bus reset starts a fresh search, so rewind the scripted bit stream.
            _bitIndex = 0;
            return true;
        }

        public override void WriteByte(byte byte_value)
        {
        }

        public override void WriteBit(bool bit_value)
        {
        }

        public override bool ReadBit()
        {
            return _bitResponses[_bitIndex++];
        }

        public override byte ReadByte()
        {
            throw new NotSupportedException();
        }

        public override IEnumerator<byte[]> GetEnumerator()
        {
            throw new NotSupportedException();
        }
    }
}
