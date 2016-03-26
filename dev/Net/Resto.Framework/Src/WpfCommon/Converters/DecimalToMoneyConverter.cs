using System;
using System.Globalization;
using System.Windows.Data;
using Resto.Framework.Common.Currency;

namespace Resto.Framework.WpfCommon.Converters
{
    [ValueConversion(typeof(decimal), typeof(string))]
    public sealed class DecimalToMoneyConverter : IValueConverter
    {
        /// <param name="value">Денежная сумма</param>
        /// <param name="targetType"></param>
        /// <param name="parameter">Формат отображения денежной суммы</param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var sum = System.Convert.ToDecimal(value);

            var moneyFormat = parameter is MoneyDisplayFormat
                                  ? (MoneyDisplayFormat)parameter
                                  : MoneyDisplayFormat.SettingsDefined; // формат по умолчанию

            switch (moneyFormat)
            {
                case MoneyDisplayFormat.SettingsDefined:
                    return sum.MoneyToString();
                case MoneyDisplayFormat.CurrencyRequired:
                    return sum.MoneyToString(true, null);
                case MoneyDisplayFormat.NumbersOnly:
                    return sum.MoneyToString(false, null);
                case MoneyDisplayFormat.FractionalPartRequired:
                    return sum.MoneyToString((bool?)null, true);
                case MoneyDisplayFormat.RoundToInteger:
                    return sum.MoneyToString((bool?)null, false);
                case MoneyDisplayFormat.CurrencyAndFractionalPartRequired:
                    return sum.MoneyToString(true, true);
                case MoneyDisplayFormat.CurrencyRequiredRoundToInteger:
                    return sum.MoneyToString(true, false);
                case MoneyDisplayFormat.NumbersOnlyFractionalPartRequired:
                    return sum.MoneyToString(false, true);
                case MoneyDisplayFormat.NumbersOnlyRoundToInteger:
                    return sum.MoneyToString(false, false);
                default:
                    throw new ArgumentOutOfRangeException("parameter", parameter, "Money format value not supported");
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
