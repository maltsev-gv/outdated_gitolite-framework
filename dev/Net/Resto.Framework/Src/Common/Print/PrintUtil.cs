using System;
using System.Collections.Generic;
using Resto.CashServer.Agent.Print.Tags.Xml;

namespace Resto.CashServer
{
    /// <summary>
    /// Класс-хелпер, содержащий впомогательные функции для печати
    /// </summary>
    public static class PrintUtil
    {
        public const string PAPERCUT =
            "-------------разрез принтера----------\n";

        // количество знаков после запятой для количества
        private const int AmountDecimalsCount = 3;
        private readonly static string AmountFormatString = "f" + AmountDecimalsCount;
        // количество знаков после запятой для цены
        private const int PriceDecimalsCount = 2;
        private readonly static string PriceFormatString = "f" + PriceDecimalsCount;
        // количество знаков после запятой для процентов в скидках и надбавках
        private const int PercentDecimalsCount = 2;
        private readonly static string PercentFormatString = string.Format("{{0:f{0}}}%", PercentDecimalsCount);

        public static Line NewUnderline()
        {
            return new Line { Symbols = "_" };
        }

        public static FillRow NewLineRow(int colCount)
        {
            return new FillRow(colCount, "-");
        }

        public static FillRow NewDoubleLineRow(int colCount)
        {
            return new FillRow(colCount, "=");
        }

        public static IEnumerable<Cell> NewLineCells(int colCount)
        {
            for (int i = 0; i < colCount; ++i)
            {
                yield return new Cell(new Line { Symbols = "-" });
            }
        }

        public static IEnumerable<Cell> NewEmptyCells(int colCount)
        {
            for (int i = 0; i < colCount; ++i)
            {
                yield return new Cell(new Np());
            }
        }

        public static Column NewTimeColumn()
        {
            return new FitToContentColumn();
        }

        public static Column NewCodeColumn()
        {
            return new FitToContentColumn();
        }

        public static Cell NewCodeCell(string code)
        {
            return new TextCell(code);
        }

        public static Column NewNameColumn()
        {
            return new Column(new FormatterAttr("split"));
        }

        public static Column NewPriceColumn()
        {
            return NewNumericColumn();
        }

        public static Cell NewTimeCell(DateTime time)
        {
            return new TextCell(FormatTime(time));
        }

        public static Cell NewLongTimeCell(DateTime time)
        {
            return new TextCell(FormatLongTime(time));
        }

        public static Cell NewPriceCell(decimal price)
        {
            return new TextCell(FormatPrice(price));
        }

        public static Cell NewNumericCell(int number)
        {
            return new TextCell(number.ToString());
        }

        public static Column NewAmountColumn()
        {
            return NewNumericColumn();
        }

        public static Column NewNumericColumn()
        {
            return new FitToContentColumn(new AlignAttr("right"));
        }

        public static Cell NewAmountCell(decimal amount)
        {
            return new TextCell(FormatAmount(amount));
        }

        public static Cell NewAmountCell(decimal amount, string measuringUnitName)
        {
            return new TextCell(string.Format("{0} {1}", FormatAmount(amount), measuringUnitName));
        }

        public static Cell NewAverageCell(decimal amount)
        {
            return new TextCell(FormatAverage(amount));
        }

        public static Cell NewAmountAndPriceCell(decimal amount, decimal price)
        {
            return new TextCell(string.Format("{0}x{1}", FormatAmount(amount), FormatPriceMin(price)));
        }

        public static string FormatAmount(decimal amount)
        {
            return decimal.Round(amount, AmountDecimalsCount) == decimal.Round(amount, 0) ?
                amount.ToString("f0") : amount.ToString(AmountFormatString);
        }

        public static string FormatAverage(decimal amount)
        {
            return amount.ToString("0.##");
        }

        /// <summary>
        /// форматирует цену как "123,45"
        /// </summary>
        public static string FormatPrice(decimal price)
        {
            return price.ToString(PriceFormatString);
        }

        /// <summary>
        /// форматирует цену как "123,45", или "123" если значение целое
        /// </summary>
        public static string FormatPriceMin(decimal price)
        {
            return decimal.Round(price, PriceDecimalsCount) == decimal.Round(price, 0) ?
                price.ToString("f0") : price.ToString(PriceFormatString);
        }

        public static string FormatPercent(decimal percent)
        {
            return decimal.Round(percent, PercentDecimalsCount) == decimal.Round(percent, 0) ?
                string.Format("{0:f0}%", percent) : string.Format(PercentFormatString, percent);
        }

        public static string FormatAveragePercent(decimal percent)
        {
            return string.Format("{0:f1}%", percent);
        }

        public static string FormatTime(DateTime time)
        {
            return time.ToString("HH:mm");
        }

        public static string FormatLongTime(DateTime time)
        {
            return time.ToString("HH:mm:ss");
        }

        public static string FormatLongDateTime(DateTime dateTime)
        {
            return dateTime.ToString("dd.MM.yyyy HH:mm");
        }

        public static string FormatDate(DateTime dateTime)
        {
            return dateTime.ToString("dd.MM.yyyy");
        }

        public static string FormatTimeSpan(TimeSpan ts)
        {
            return string.Format("{0:00}:{1:00}:{2:00}", ts.Hours + ts.Days * 24,
                ts.Minutes, ts.Seconds);
        }
    }
}