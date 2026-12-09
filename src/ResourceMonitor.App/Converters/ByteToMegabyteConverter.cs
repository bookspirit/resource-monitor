using System;

using Microsoft.UI.Xaml.Data;

namespace ResourceMonitor.Converters
{
    /// <summary>
    /// Converts a byte count to a human-readable megabyte string.
    /// </summary>
    public sealed class ByteToMegabyteConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is null)
            {
                return "-";
            }

            var bytes = System.Convert.ToDouble(value);
            return (bytes / 1024d / 1024d).ToString("N1") + " MB";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }
}
