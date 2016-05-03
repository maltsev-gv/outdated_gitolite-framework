using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.Common.Currency
{
    public static class IikoNetCurrencyHelper
    {
        /// <summary>
        /// Заглушка для хардкода валют iiko.NET
        /// </summary>
        internal sealed class SimpleCurrencyImpl : ICurrency
        {
            public string IsoName { get; set; }
            public string ShortNameForGui { get; set; }
            public string ShortName { get; set; }
            public string CentName { get; set; }
            public bool ShowFractionalPart { get; set; }
            public bool ShowCurrency { get; set; }
            public bool ShowCurrencyAfterSum { get; set; }
            public List<int> Denominations { get; set; }
            public decimal MinimumDenomination { get; set; }
            public int DisplayPrecision { get; set; }
            public string Code { get; set; }
        }

        public static readonly ICurrency DefaultCurrency
            = new SimpleCurrencyImpl
            {
                IsoName = "RUB",
                CentName = "коп.",
                ShortName = "руб.",
                ShortNameForGui = "р.",
                ShowCurrency = true,
                ShowCurrencyAfterSum = true,
                ShowFractionalPart = true,
            };

        private static readonly ICurrency RubWoKop
           = new SimpleCurrencyImpl
           {
               IsoName = "RUB_wo_KOP",
               CentName = "коп.",
               ShortName = "руб.",
               ShortNameForGui = "р.",
               ShowCurrency = true,
               ShowCurrencyAfterSum = true,
               ShowFractionalPart = true,
           };

        private static readonly ICurrency BritishPound
        = new SimpleCurrencyImpl
        {
            IsoName = "GBP",
            CentName = "penny",
            ShortName = "pound",
            ShortNameForGui = "pound",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true,
        };

        private static readonly ICurrency VietnameseDong = new SimpleCurrencyImpl()
        {
            IsoName = "VND",
            CentName = "xu",
            ShortName = "Đồng",
            ShortNameForGui = "Đồng",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = false
        };
        private static readonly ICurrency UkrainianHryvnia = new SimpleCurrencyImpl()
        {
            IsoName = "UAH",
            CentName = "коп.",
            ShortName = "грн.",
            ShortNameForGui = "грн.",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency KazakhstaniTenge = new SimpleCurrencyImpl()
        {
            IsoName = "KZT",
            CentName = "tïın",
            ShortName = "kzt",
            ShortNameForGui = "kzt",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency Usd = new SimpleCurrencyImpl()
        {
            IsoName = "USD",
            CentName = "cent",
            ShortName = "usd",
            ShortNameForGui = "usd",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency MoldovanLeu = new SimpleCurrencyImpl()
        {
            IsoName = "MDL",
            CentName = "bani",
            ShortName = "л.",
            ShortNameForGui = "л.",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency BelarusianRuble = new SimpleCurrencyImpl()
        {
            IsoName = "BYR",
            ShortName = "бел. руб.",
            ShortNameForGui = "бел. руб.",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = false
        };

        private static readonly ICurrency Euro = new SimpleCurrencyImpl()
        {
            IsoName = "EUR",
            CentName = "cent",
            ShortName = "euro",
            ShortNameForGui = "euro",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency Azn = new SimpleCurrencyImpl()
        {
            IsoName = "AZN",
            CentName = "qep",
            ShortName = "azn",
            ShortNameForGui = "azn",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        //Армянский драм
        private static readonly ICurrency Amd = new SimpleCurrencyImpl()
        {
            IsoName = "AMD",
            ShortName = "amd",
            ShortNameForGui = "amd",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = false
        };

        public static readonly ICurrency DefaultBonusCurrency
            = new SimpleCurrencyImpl
            {
                IsoName = "RUBIIKONET",
                CentName = "коп.",
                ShortName = "руб. iikoCard",
                ShortNameForGui = "р. iikoCard",
                ShowCurrency = true,
                ShowCurrencyAfterSum = true,
                ShowFractionalPart = true,
            };

        private static readonly ICurrency VietnameseBonusDong = new SimpleCurrencyImpl()
        {
            IsoName = "VND",
            CentName = "xu",
            ShortName = "thưởng",
            ShortNameForGui = "thưởng",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = false
        };

        private static readonly ICurrency UkrainianBonusHryvnia = new SimpleCurrencyImpl()
        {
            IsoName = "UAHIIKONET",
            CentName = "коп.",
            ShortName = "грн. iikoCard",
            ShortNameForGui = "грн. iikoCard",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency KazakhstaniBonusTenge = new SimpleCurrencyImpl()
        {
            IsoName = "KZT",
            CentName = "tïın",
            ShortName = "kzt",
            ShortNameForGui = "kzt",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency MoldovanBonusLeu = new SimpleCurrencyImpl()
        {
            IsoName = "MDL",
            CentName = "bani",
            ShortName = "л.",
            ShortNameForGui = "л.",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency BelarusianBonusRuble = new SimpleCurrencyImpl()
        {
            IsoName = "BYR",
            ShortName = "бел. руб.",
            ShortNameForGui = "бел. руб.",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = false
        };

        private static readonly ICurrency UsdBonus = new SimpleCurrencyImpl()
        {
            IsoName = "USD",
            CentName = "cent",
            ShortName = "usd",
            ShortNameForGui = "usd",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency EuroBonus = new SimpleCurrencyImpl()
        {
            IsoName = "EUR",
            CentName = "cent",
            ShortName = "euro",
            ShortNameForGui = "euro",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency AznBonus = new SimpleCurrencyImpl()
        {
            IsoName = "AZN",
            CentName = "qep",
            ShortName = "azn",
            ShortNameForGui = "azn",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = true
        };

        private static readonly ICurrency AmdBonus = new SimpleCurrencyImpl()
        {
            IsoName = "AMD",
            ShortName = "amd",
            ShortNameForGui = "amd",
            ShowCurrency = true,
            ShowCurrencyAfterSum = true,
            ShowFractionalPart = false
        };

        private static readonly ICurrency BritishPoundBonus
           = new SimpleCurrencyImpl
           {
               IsoName = "GBP",
               CentName = "penny",
               ShortName = "pound",
               ShortNameForGui = "pound",
               ShowCurrency = true,
               ShowCurrencyAfterSum = true,
               ShowFractionalPart = true,
           };

        private static readonly Dictionary<string, ICurrency> availableCurrencies;
        private static readonly Dictionary<string, ICurrency> availableBonusCurrencies;
        private static readonly Dictionary<string, string> currenciesToBonusCurrenciesMapping;

        static IikoNetCurrencyHelper()
        {
            // Валюты, поддерживаемые iiko.NET
            availableCurrencies
                = new Dictionary<string, ICurrency>
                      {
                          { DefaultCurrency.IsoName, DefaultCurrency}, 
                          { VietnameseDong.IsoName, VietnameseDong }, 
                          { UkrainianHryvnia.IsoName, UkrainianHryvnia},
                          { KazakhstaniTenge.IsoName, KazakhstaniTenge},
                          { MoldovanLeu.IsoName, MoldovanLeu},
                          { BelarusianRuble.IsoName, BelarusianRuble},
                          { Euro.IsoName, Euro},
                          { Azn.IsoName, Azn},
                          { Usd.IsoName, Usd},
                          { Amd.IsoName, Amd},
                          { RubWoKop.IsoName, RubWoKop},
                          { BritishPound.IsoName, BritishPound},
                      };

            // "Бонусные" валюты, поддерживаемые iiko.NET
            availableBonusCurrencies
                = new Dictionary<string, ICurrency>
                      {
                          {DefaultBonusCurrency.IsoName, DefaultBonusCurrency},
                          {VietnameseBonusDong.IsoName, VietnameseBonusDong},
                          {UkrainianBonusHryvnia.IsoName, UkrainianBonusHryvnia},
                          {KazakhstaniBonusTenge.IsoName, KazakhstaniBonusTenge},
                          {MoldovanBonusLeu.IsoName, MoldovanBonusLeu},
                          {BelarusianBonusRuble.IsoName, BelarusianBonusRuble},
                          {EuroBonus.IsoName, EuroBonus},
                          {AznBonus.IsoName, AznBonus},
                          {UsdBonus.IsoName, Usd},
                          {AmdBonus.IsoName, AmdBonus},
                          {BritishPoundBonus.IsoName, BritishPoundBonus},
                      };

            // Маппинг Валюта - Бонусная валюта
            currenciesToBonusCurrenciesMapping
                = new Dictionary<string, string>
                      {
                          {DefaultCurrency.IsoName, DefaultBonusCurrency.IsoName},
                          {VietnameseDong.IsoName, VietnameseBonusDong.IsoName},
                          {UkrainianHryvnia.IsoName, UkrainianBonusHryvnia.IsoName},
                          {KazakhstaniTenge.IsoName, KazakhstaniBonusTenge.IsoName},
                          {MoldovanLeu.IsoName, MoldovanBonusLeu.IsoName},
                          {BelarusianRuble.IsoName, BelarusianBonusRuble.IsoName},
                          {Euro.IsoName, EuroBonus.IsoName},
                          {Azn.IsoName, AznBonus.IsoName},
                          {Amd.IsoName, AmdBonus.IsoName},
                          {Usd.IsoName, UsdBonus.IsoName},
                          {RubWoKop.IsoName, DefaultBonusCurrency.IsoName},
                          {BritishPound.IsoName, BritishPoundBonus.IsoName}
                      };
        }

        /// <summary>
        /// Список доступных валют
        /// </summary>
        [NotNull]
        public static ICurrency[] GetAvailableCurrencies()
        {
            return availableCurrencies.Values.ToArray();
        }

        /// <summary>
        /// Валюта по коду
        /// </summary>
        public static ICurrency GetCurrencyByIsoName(string isoName)
        {
            return availableCurrencies[isoName];
        }

        /// <summary>
        /// Валюта по коду, если валюта не найдена, то валюта по умолчанию.
        /// </summary>
        /// <param name="isoName">Код валюты</param>
        /// <returns>Валюта</returns>
        public static ICurrency GetCurrencyByIsoNameOrDefault(string isoName)
        {
            return !string.IsNullOrEmpty(isoName) && availableCurrencies.ContainsKey(isoName) ? GetCurrencyByIsoName(isoName) : DefaultCurrency;
        }

        /// <summary>
        /// Бонусная "валюта" по коду соответствующей валюты
        /// </summary>
        public static ICurrency GetBonusCurrencyByCurrencyIsoName(string isoName)
        {
            return availableBonusCurrencies[currenciesToBonusCurrenciesMapping[isoName]];
        }
    }
}
