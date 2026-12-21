using System;
using System.Collections.Generic;
using System.Device.I2c;

namespace Rinsen.IoT.OneWire.Tests
{
    /// <summary>
    /// In-memory fake of <see cref="I2cDevice"/> for unit tests. Records writes and
    /// serves scripted read responses.
    /// </summary>
    public class FakeI2cDevice : I2cDevice
    {
        private readonly I2cConnectionSettings _connectionSettings;
        private readonly Queue<byte> _readResponses = new Queue<byte>();

        public FakeI2cDevice(int busId = 1, int address = 0x18)
        {
            _connectionSettings = new I2cConnectionSettings(busId, address);
        }

        public int DisposeCallCount { get; private set; }

        public List<byte[]> Writes { get; } = new List<byte[]>();

        public override I2cConnectionSettings ConnectionSettings => _connectionSettings;

        /// <summary>
        /// Queue the bytes that the next Read/WriteRead calls should return.
        /// </summary>
        public void EnqueueReadResponses(params byte[] bytes)
        {
            foreach (var b in bytes)
            {
                _readResponses.Enqueue(b);
            }
        }

        public override void Write(ReadOnlySpan<byte> buffer)
        {
            Writes.Add(buffer.ToArray());
        }

        public override void Read(Span<byte> buffer)
        {
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] = _readResponses.Count > 0 ? _readResponses.Dequeue() : (byte)0;
            }
        }

        public override void WriteRead(ReadOnlySpan<byte> writeBuffer, Span<byte> readBuffer)
        {
            Writes.Add(writeBuffer.ToArray());

            for (int i = 0; i < readBuffer.Length; i++)
            {
                readBuffer[i] = _readResponses.Count > 0 ? _readResponses.Dequeue() : (byte)0;
            }
        }

        protected override void Dispose(bool disposing)
        {
            DisposeCallCount++;
            base.Dispose(disposing);
        }
    }
}
