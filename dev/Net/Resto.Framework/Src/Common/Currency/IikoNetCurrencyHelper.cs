using System.Collections.Generic;
using System.Linq;

namespace Resto.Framework.Common.Currency
{
    public static class IikoNetCurrencyHelper
    {
        internal sealed class DummyCurrencyImpl : ICurrency
        {
            public string IsoName { get; set; }

            public string ShortNameForGui { get; set; }

            public string ShortName { get; set; }

            public string CentName { get; set; }

            public bool ShowFractionalPart { get; set; }

            public bool ShowCurrency { get; set; }

            public bool ShowCurrencyAfterSum { get; set; }

            public List<int> Denominations { get; set; }

            public string Code { get; set; }
        }

        private static readonly ICurrency tempCurrency = new DummyCurrencyImpl {IsoName = "RUB"};
        private static readonly ICurrency tempBonus = new DummyCurrencyImpl { IsoName = "iikoNetBonus" };

        private static readonly Dictionary<string, ICurrency> availableCurrencies;
        private static readonly Dictionary<string, ICurrency> availableBonusCurrencies;
        private static readonly Dictionary<string, string> currenciesToBonusCurrenciesMapping;

        static IikoNetCurrencyHelper()
        {
            availableCurrencies = new Dictionary<string, ICurrency> { { tempCurrency.IsoName, tempCurrency } };
            availableBonusCurrencies = new Dictionary<string, ICurrency> { { tempBonus.IsoName, tempBonus } };
            currenciesToBonusCurrenciesMapping = new Dictionary<string, string> { { tempCurrency.IsoName, tempBonus.IsoName } };
        }

        /// <summary>
        /// Список доступных валют
        /// </summary>
        /// <returns></returns>
        public static ICurrency[] GetAvailableCurrencies()
        {
            return availableCurrencies.Values.ToArray();
        }

        /// <summary>
        /// Валюта по коду
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static ICurrency GetCurrencyByCode(string code)
        {
            return availableCurrencies[code];
        }

        /// <summary>
        /// Бонусная "валюта" по коду соответствующей валюты
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public static ICurrency GetBonusCurrencyByCurrencyCode(string code)
        {
            return availableBonusCurrencies[currenciesToBonusCurrenciesMapping[code]];
        }
    }
}