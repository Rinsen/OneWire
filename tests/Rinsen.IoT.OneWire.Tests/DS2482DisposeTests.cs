using Xunit;

namespace Rinsen.IoT.OneWire.Tests
{
    public class DS2482DisposeTests
    {
        [Fact]
        public void Dispose_DS2482_100_OwnedI2cDevice_DisposesI2cDevice()
        {
            // Regression: the dispose check was inverted (!_disposeI2cDevice), so I2C
            // devices created by the factory were leaked and user-provided devices were disposed.
            var fakeI2cDevice = new FakeI2cDevice();
            using (var ds2482_100 = new DS2482_100(fakeI2cDevice, disposeI2cDevice: true))
            {
            }

            Assert.Equal(1, fakeI2cDevice.DisposeCallCount);
        }

        [Fact]
        public void Dispose_DS2482_100_UserOwnedI2cDevice_DoesNotDisposeI2cDevice()
        {
            var fakeI2cDevice = new FakeI2cDevice();
            using (var ds2482_100 = new DS2482_100(fakeI2cDevice, disposeI2cDevice: false))
            {
            }

            Assert.Equal(0, fakeI2cDevice.DisposeCallCount);
        }

        [Fact]
        public void Dispose_DS2482_800_OwnedI2cDevice_DisposesI2cDevice()
        {
            var fakeI2cDevice = new FakeI2cDevice();
            using (var ds2482_800 = new DS2482_800(fakeI2cDevice, disposeI2cDevice: true))
            {
            }

            Assert.Equal(1, fakeI2cDevice.DisposeCallCount);
        }

        [Fact]
        public void Dispose_DS2482_800_UserOwnedI2cDevice_DoesNotDisposeI2cDevice()
        {
            var fakeI2cDevice = new FakeI2cDevice();
            using (var ds2482_800 = new DS2482_800(fakeI2cDevice, disposeI2cDevice: false))
            {
            }

            Assert.Equal(0, fakeI2cDevice.DisposeCallCount);
        }
    }
}
