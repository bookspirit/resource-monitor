using ResourceMonitor.Core;
using Xunit;

namespace ResourceMonitor.Core.Tests
{
    public class FormatToolTests
    {
        [Theory]
        [InlineData(1024d, 1d)]
        [InlineData(1536d, 1.5d)]
        [InlineData(0d, 0d)]
        public void ByteToKByte_ConvertsUsing1024(double input, double expected)
        {
            Assert.Equal(expected, FormatTool.ByteToKByte(input));
        }

        [Theory]
        [InlineData(1024d * 1024d, 1d)]
        [InlineData(1024d * 1024d * 2.5d, 2.5d)]
        public void ByteToMByte_ConvertsUsing1024(double input, double expected)
        {
            Assert.Equal(expected, FormatTool.ByteToMByte(input));
        }

        [Theory]
        [InlineData(1024d * 1024d * 1024d, 1d)]
        [InlineData(1024d * 1024d * 1024d * 8d, 8d)]
        public void ByteToGByte_ConvertsUsing1024(double input, double expected)
        {
            Assert.Equal(expected, FormatTool.ByteToGByte(input));
        }

        [Theory]
        [InlineData(1.234, 1.23)]
        [InlineData(1.235, 1.24)]
        [InlineData(1.0, 1.0)]
        public void Round2_RoundsToTwoDecimals(double input, double expected)
        {
            Assert.Equal(expected, FormatTool.Round2(input));
        }

        [Theory]
        [InlineData(1000d, 1d)]
        [InlineData(2500d, 2.5d)]
        public void ToK_ConvertsUsing1000(double input, double expected)
        {
            Assert.Equal(expected, FormatTool.ToK(input));
        }
    }
}
