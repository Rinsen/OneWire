using System.Collections;
using System.Collections.Generic;
using Rinsen.IoT.OneWire.Abstractions;

namespace Rinsen.IoT.OneWire.Tests
{
    /// <summary>
    /// Scripted <see cref="OneWireMaster"/> that records written bytes and serves a
    /// fixed scratchpad from <see cref="ReadByte"/>.
    /// </summary>
    public class ScriptedOneWireMaster : OneWireMaster
    {
        private readonly byte[] _scratchpad;
        private int _readIndex;

        public ScriptedOneWireMaster(byte[] scratchpad)
        {
            _scratchpad = scratchpad;
        }

        public List<byte> WrittenBytes { get; } = new List<byte>();

        public override bool Reset()
        {
            // A reset starts a new transaction, so rewind the scripted read stream. This
            // makes the master repeatable for multiple (including concurrent) transactions.
            _readIndex = 0;
            return true;
        }

        public override void WriteByte(byte byte_value)
        {
            WrittenBytes.Add(byte_value);
        }

        public override void WriteBit(bool bit_value)
        {
        }

        public override bool ReadBit()
        {
            return false;
        }

        public override byte ReadByte()
        {
            return _scratchpad[_readIndex++];
        }

        public override IEnumerator<byte[]> GetEnumerator()
        {
            throw new System.NotSupportedException();
        }
    }
}
