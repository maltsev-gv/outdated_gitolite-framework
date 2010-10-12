using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using JetBrains.Annotations;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    public static class Bindings
    {
        [UsedImplicitly]
        public static readonly DependencyProperty FormatProperty =
            DependencyProperty.RegisterAttached("Format", typeof(string), typeof(Bindings));

        public static string GetFormat(object element)
        {
            var binding = (Binding)element;
            if (binding.Converter is StringFormatConverter)
                return ((StringFormatConverter) binding.Converter).Format;
            return string.Empty;
        }

        public static void SetFormat(object element, string stringFormat)
        {
            var binding = (Binding) element;
            if (binding.Converter == null)
                binding.Converter = new StringFormatConverter(stringFormat);
        }

        private sealed class StringFormatConverter : IValueConverter
        {
            public string Format { get; private set; }
            
            public StringFormatConverter(string format)
            {
                Format = format;
            }

            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                return string.Format(CultureInfo.CurrentUICulture, GetEffectiveStringFormat(Format), value);
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotSupportedException();
            }

            private static string GetEffectiveStringFormat(string stringFormat)
            {
                if (stringFormat.IndexOf('{') < 0)
                {
                    stringFormat = "{0:" + stringFormat + "}";
                }
                return stringFormat;
            }
        }
    }
}