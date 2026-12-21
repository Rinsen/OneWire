using Xunit;

namespace Rinsen.IoT.OneWire.Tests
{
    public class DS2482DeviceFactoryTests
    {
        [Theory]
        [InlineData(false, false, (byte)0x18)]
        [InlineData(true, false, (byte)0x19)]
        [InlineData(false, true, (byte)0x1A)]
        [InlineData(true, true, (byte)0x1B)]
        public void DS2482_100_Address_Calculated_From_Ad0_And_Ad1(bool ad0, bool ad1, byte expected)
        {
            Assert.Equal(expected, DS2482DeviceFactory.CalculateDS2482_100Address(ad0, ad1));
        }

        [Theory]
        [InlineData(false, false, false, (byte)0x18)]
        [InlineData(true, false, false, (byte)0x19)]
        [InlineData(false, true, false, (byte)0x1A)]
        [InlineData(true, true, false, (byte)0x1B)]
        [InlineData(false, false, true, (byte)0x1C)]
        [InlineData(true, false, true, (byte)0x1D)]
        [InlineData(false, true, true, (byte)0x1E)]
        [InlineData(true, true, true, (byte)0x1F)]
        public void DS2482_800_Address_Calculated_From_Ad0_Ad1_And_Ad2(bool ad0, bool ad1, bool ad2, byte expected)
        {
            Assert.Equal(expected, DS2482DeviceFactory.CalculateDS2482_800Address(ad0, ad1, ad2));
        }

        [Fact]
        public void DS2482_800_Address_Uses_Ad2_Pin()
        {
            // Regression: ad2 was previously ignored (the ad1 branch was duplicated),
            // so CreateDS2482_800(false, false, true) resolved to 0x18 instead of 0x1C.
            Assert.Equal(0x1C, DS2482DeviceFactory.CalculateDS2482_800Address(false, false, true));
            Assert.Equal(0x1D, DS2482DeviceFactory.CalculateDS2482_800Address(true, false, true));
            Assert.Equal(0x1E, DS2482DeviceFactory.CalculateDS2482_800Address(false, true, true));
            Assert.Equal(0x1F, DS2482DeviceFactory.CalculateDS2482_800Address(true, true, true));
        }
    }
}
