using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Resto.Framework.WpfCommon.Converters
{
    [ValueConversion(typeof(byte[]), typeof(BitmapImage))]
    public sealed class ByteArrayToImageConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null ? ConvertByteArrayToBitMapImage((byte[])value) : null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }

        #endregion

        public BitmapImage ConvertByteArrayToBitMapImage(byte[] imageByteArray)
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.StreamSource = new MemoryStream(imageByteArray);
            image.EndInit();
            return image;
        }
    }
}