using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Specialized;
using System.Linq;
using Resto.Framework.Properties;

namespace Resto.Framework.Common.Currency
{
    /// <summary>
    /// Информация про формам валюты в разных падежах
    /// </summary>
    public sealed class CurrencyCasesInfo
    {
        public readonly bool Male;
        public readonly string SeniorOne, SeniorTwo, SeniorFive;
        public readonly string JuniorOne, JuniorTwo, JuniorFive;
        public readonly string Description;

        public CurrencyCasesInfo(bool male, string description, string seniorOne, string seniorTwo, string seniorFive, string juniorOne, string juniorTwo, string juniorFive)
        {
            Male = male;
            SeniorOne = seniorOne;
            Description = description;
            SeniorTwo = seniorTwo;
            SeniorFive = seniorFive;
            JuniorOne = juniorOne;
            JuniorTwo = juniorTwo;
            JuniorFive = juniorFive;
        }
    };

    /// <summary>
    /// Список для поддержки дополнительных вариантов имен валют.
    /// </summary>
    public enum CurrencyNameType
    {
        /// именительный падеж (Кто? Что?) единственное число
        NominativeOne = 0,      // рубль
        /// именительный падеж (Кто? Что?) множественное число
        NominativeMany,         // рубли
        /// для чеков
        Forcheck,
        /// родительный падеж (Кого? Чего?)
        GenetiveOne,            // рубля
        GenetiveMany,           // рублей
        /// дательный падеж (Кому? Чему?)
        DativeOne,              // рублю
        DativeMany,             // рублям
        // винительный падеж (Кого? Что?)
        AccusativeOne,          // рубль
        AccusativeMany,         // рубли
        // творительный падеж (Кем? Чем?)
        InstrumentalOne,        // рублем
        InstrumentalMany,       // рублями
        // предложный падеж (О ком? О чем?)
        PrepositionalOne,       // рубле
        PrepositionalMany       // рублях
    }

    /// <summary>
    /// Класс для получения настроек валюты в системе (GUI,отчёты).
    /// </summary>
    public static partial class CurrencyHelper
    {
        public static readonly int[] DefaultDenominations = new[] { 1, 5, 10, 50, 100, 500, 1000, 5000 };
        private static readonly HybridDictionary currencyTypes = new HybridDictionary();
        private static readonly Dictionary<string, int> currencyToFractionalPartLength = new Dictionary<string, int>();
        private static readonly Dictionary<string, decimal> currencyToMaxPayInOutSum = new Dictionary<string, decimal>();
        private static readonly Dictionary<string, bool> calculateSumOnCashRegisterDictionary = new Dictionary<string, bool>();
        private static readonly HybridDictionary currencies = new HybridDictionary();

        public static HybridDictionary Currencies
        {
            get { return currencies; }
        }

        private static ICurrencyProvider cachedCurrencyProvider;
        private static Func<ICurrencyProvider> currencyProviderResolver;

        public static void SetCurrencyProviderResolver(Func<ICurrencyProvider> resolver)
        {
            cachedCurrencyProvider = null;
            currencyProviderResolver = resolver;
        }

        public static ICurrencyProvider CurrencyProvider
        {
            get
            {
                if (cachedCurrencyProvider != null)
                    return cachedCurrencyProvider;
                if (currencyProviderResolver == null)
                    throw new InvalidOperationException("Use SetCurrencyProviderResolver() first.");
                cachedCurrencyProvider = currencyProviderResolver();
                return cachedCurrencyProvider;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isoName"></param>
        /// <param name="fractionalPartLength">Длина дробной части (количество значимых цифр после запятой) регистрируемой валюты 
        /// (например, у узбекского сома не существует "копеек", поэтому этот параметр в этом случае равен 0,
        /// у рублей или долларов, соотвественно равен 2)
        /// </param>
        /// <param name="male">Мужской ли род</param>
        /// <param name="seniorOne">Название типа "один рубль"</param>
        /// <param name="seniorMany">Название типа "рубли"</param>
        /// <param name="seniorForCheck">Название для чека типа "в рублях"</param>
        /// <param name="seniorTwo">Название типа "два рубля"</param>
        /// <param name="seniorFive">Название типа "пять рубля"</param>
        /// <param name="maxPayInOutSum">Наксимальная сумма внесения</param>
        /// <param name="calculateSumOnCashRegister">Флаг, указывает передавать ли на ФР стоимость одной единицы и количество
        /// или подсчитывать итоговую сумму в соотвествии с настройками валюты и в качестве количева передавать единиц.
        /// Сделано для валюты "Рубли без копеек". С появлением суммовых скидок, можно будет убрать (валюту и флаг).</param>
        /// <param name="description">Описание</param>
        /// <param name="juniorOne">Название типа "одна копейка"</param>
        /// <param name="juniorTwo">Название типа "две копейки"</param>
        /// <param name="juniorFive">Название типа "пять копеек"</param>
        /// <param name="dativeOne"> </param>
        /// <param name="dativeMany"> </param>
        /// <param name="accusativeOne"> </param>
        /// <param name="accusativeMany"> </param>
        /// <param name="instrumentalOne"> </param>
        /// <param name="instrumentalMany"> </param>
        /// <param name="prepositionalOne"> </param>
        private static void Register(string isoName, int fractionalPartLength,
          decimal maxPayInOutSum, bool calculateSumOnCashRegister,
            string description, bool male, 
            string seniorOne, string seniorTwo, string seniorFive, string seniorForCheck, string seniorMany,
            string juniorOne, string juniorTwo, string juniorFive,

            string dativeOne, string dativeMany, string accusativeOne, string accusativeMany,
            string instrumentalOne, string instrumentalMany, string prepositionalOne)
        {
            var types = new HybridDictionary();
            if (!string.IsNullOrEmpty(seniorOne)) types.Add(CurrencyNameType.NominativeOne, seniorOne);
            if (!string.IsNullOrEmpty(seniorMany)) types.Add(CurrencyNameType.NominativeMany, seniorMany);
            if (!string.IsNullOrEmpty(seniorForCheck)) types.Add(CurrencyNameType.Forcheck, seniorForCheck);
            if (!string.IsNullOrEmpty(seniorTwo)) types.Add(CurrencyNameType.GenetiveOne, seniorTwo);
            if (!string.IsNullOrEmpty(seniorFive)) types.Add(CurrencyNameType.GenetiveMany, seniorFive);
            if (!string.IsNullOrEmpty(dativeOne)) types.Add(CurrencyNameType.DativeOne, dativeOne);
            if (!string.IsNullOrEmpty(dativeMany)) types.Add(CurrencyNameType.DativeMany, dativeMany);
            if (!string.IsNullOrEmpty(accusativeOne)) types.Add(CurrencyNameType.AccusativeOne, accusativeOne);
            if (!string.IsNullOrEmpty(accusativeMany)) types.Add(CurrencyNameType.AccusativeMany, accusativeMany);
            if (!string.IsNullOrEmpty(instrumentalOne)) types.Add(CurrencyNameType.InstrumentalOne, instrumentalOne);
            if (!string.IsNullOrEmpty(instrumentalMany)) types.Add(CurrencyNameType.InstrumentalMany, instrumentalMany);
            if (!string.IsNullOrEmpty(prepositionalOne)) types.Add(CurrencyNameType.PrepositionalOne, prepositionalOne);
            if (!string.IsNullOrEmpty(seniorForCheck)) types.Add(CurrencyNameType.PrepositionalMany, seniorForCheck);
            currencyTypes.Add(isoName, types);

            currencyToFractionalPartLength.Add(isoName, fractionalPartLength);
            currencyToMaxPayInOutSum.Add(isoName, maxPayInOutSum);
            calculateSumOnCashRegisterDictionary[isoName] = calculateSumOnCashRegister;

            var info = new CurrencyCasesInfo(male, description, seniorOne, seniorTwo, seniorFive, juniorOne, juniorTwo, juniorFive);
            currencies.Add(isoName, info);
        }

        /// <summary>
        /// Возвращает наименование валюты для отображения в графическом интерфейсе (в BackOffice, FrontOffice etc.)
        /// </summary>
        /// <returns></returns>
        public static string GuiCurrencyName
        {
            get { return CurrencyProvider.Currency != null ? CurrencyProvider.Currency.ShortNameForGui : string.Empty; }
        }

        /// <summary>
        /// Возвращает наименование основной ед. изм. валюты с учётом запрашиваемого типа, если тип не указан
        /// возвращает полное наименование валюты.
        /// </summary>
        private static string GetCurrencyNameType(CurrencyNameType? type)
        {
            return GetCurrencyNameType(CurrencyProvider.Currency, type);
        }

        public static string GetFullName(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, null);
        }

        private static string GetCurrencyNameType(this ICurrency currency, CurrencyNameType? type)
        {
            var isoName = currency.IsoName;

            if (type.HasValue)
            {
                if (currencyTypes.Contains(isoName))
                {
                    return (string)((HybridDictionary)(currencyTypes[isoName]))[type];
                }
            }
            return currencies.Contains(isoName) ? ((CurrencyCasesInfo)currencies[isoName]).Description : string.Empty;            
        }

        #region Падежи

        /// <summary>
        /// Именительный падеж единственное число (Кто? Что?) [рубль]
        /// </summary>
        public static string GetNominativeOne(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.NominativeOne);
        }

        /// <summary>
        /// Именительный падеж, множественное число (Кто? Что?) [рубли]
        /// </summary>
        public static string GetNominativeMany(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.NominativeMany);
        }

        /// <summary>
        /// Родительный падеж, единственное число (Кого? Чего?) [рубля]
        /// </summary>
        public static string GetGenetiveOne(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.GenetiveOne);
        }

        /// <summary>
        /// Родительный падеж, множественное число (Кого? Чего?) [рублей]
        /// </summary>
        public static string GetGenetiveMany(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.GenetiveMany);
        }

        /// <summary>
        /// Дательный падеж, единственное число (Кому? Чему?) [рублю]
        /// </summary>
        public static string GetDativeOne(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.DativeOne);
        }

        /// <summary>
        /// Дательный падеж, множественное число (Кому? Чему?) [рублям]
        /// </summary>
        public static string GetDativeMany(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.DativeMany);
        }

        /// <summary>
        /// Винительный падеж, единственное число (Кого? Что?) [рубль]
        /// </summary>
        public static string GetAccusativeOne(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.AccusativeOne);
        }

        /// <summary>
        /// Винительный падеж, множественное число (Кого? Что?) [рубли]
        /// </summary>
        public static string GetAccusativeMany(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.AccusativeMany);
        }

        /// <summary>
        /// Творительный падеж, единственное число (Кем? Чем?) [рублем]
        /// </summary>
        public static string GetInstrumentalOne(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.InstrumentalOne);
        }

        /// <summary>
        /// Творительный падеж, множественное число (Кем? Чем?) [рублями]
        /// </summary>
        public static string GetInstrumentalMany(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.InstrumentalMany);
        }

        /// <summary>
        /// Предложный падеж, единственное число (О ком? О чем?) [рубле]
        /// </summary>
        public static string GetPrepositionalOne(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.PrepositionalOne);
        }

        /// <summary>
        /// Предложный падеж, множественное число (О ком? О чем?) [рублях]
        /// </summary>
        public static string GetPrepositionalMany(this ICurrency currency)
        {
            return GetCurrencyNameType(currency, CurrencyNameType.PrepositionalMany);
        }

        #endregion

        /// <summary>
        /// Преобразует число и возвращает его в строковой(печатной) форме.
        /// Эта функция используется при оформлении печатных форм для которых в нормативной документации
        /// присутствует требование об указании суммы прописью.
        /// Указывается также полное название денежных единиц в правильном склонении.
        /// </summary>
        /// <param name="value">сумма</param>
        /// <returns></returns>
        public static string CreateCurrencyStr(this decimal value)
        {
            return CreateCurrencyStr(value, CurrencyProvider.Currency);
        }

        public static string CreateCurrencyStr(this decimal value, ICurrency currency)
        {
            var isoName = currency.IsoName;
            if (!currencies.Contains(isoName))
                throw new ArgumentOutOfRangeException("value", string.Format(CurrencyResources.CurrencyConvertercCurrencyNotRegistered, currency));

            var info = (CurrencyCasesInfo)currencies[isoName];
            return MoneyToString(value, info.Male,
                                 info.SeniorOne, info.SeniorTwo, info.SeniorFive,
                                 info.JuniorOne, info.JuniorTwo, info.JuniorFive);           
        }


        /// <summary>
        /// Получает по имени валюты длину ее дробной части 
        /// </summary>
        /// <param name="currencyIsoName">Имя валюты</param>
        /// <returns></returns>
        public static int GetCurrencyFractionalPartLength(string currencyIsoName)
        {
            return currencyToFractionalPartLength[currencyIsoName];
        }

        /// <summary>
        /// Получает по объекту валюты длину ее дробной части 
        /// </summary>
        public static int FractionalPartLength(this ICurrency currency)
        {
            return currencyToFractionalPartLength[currency.IsoName];
        }

        /// <summary>
        /// Длина дробной части текущей (указанной в BackOffice) валюты
        /// </summary>
        public static int CurrentCurrencyFractionalPartLength
        {
            get
            {
                return CurrencyProvider.Currency.FractionalPartLength();
            }
        }

        public static ICollection<int> CurrencyDenominations
        {
            get
            {
                if (CurrencyProvider.Currency == null)
                    return DefaultDenominations;
                var currencyDenominations = CurrencyProvider.Currency.Denominations;
                if (currencyDenominations == null || currencyDenominations.Count == 0)
                    return DefaultDenominations;

                return currencyDenominations
                    .Concat(Enumerable.Repeat(0, 7))
                    .Take(8)
                    .ToList();
            }
        }

        /// <summary>
        /// Максимальная сумма внесения/изъятия для текущей валюты
        /// </summary>
        public static decimal MaxPayInOutSum
        {
            get { return currencyToMaxPayInOutSum[CurrencyProvider.Currency.IsoName]; }
        }

        /// <summary>
        /// Отдавать ли вычисление суммы товара ФРу
        /// </summary>
        public static bool CalculateItemSumOnCashRegister
        {
            get { return calculateSumOnCashRegisterDictionary[CurrencyProvider.Currency.IsoName]; }
        }

        /// <summary>
        /// Округление денежных сумм в соотвествии с длиной дробной части (<see cref="CurrentCurrencyFractionalPartLength"/>) текущей валюты
        /// </summary>
        /// <param name="money">Денежная величина, которую нужно округлить</param>
        /// <returns>Округленное значение</returns>
        public static decimal CurrencySpecificMoneyRound(this decimal money)
        {
            return money.MoneyRound(CurrentCurrencyFractionalPartLength);
        }

        public static decimal CurrencySpecificMoneyRound(this decimal money, ICurrency currency)
        {
            return money.MoneyRound(currency.FractionalPartLength());
        }

        /// <summary>
        /// Корректирует суммы массива sums так, чтобы sums.Sum() оказалась равной expectedSum с учетом округления 
        /// в соответствии с длиной дробной части текущей валюты, и каждый из элементов был округлен в соответствии с длиной дробной части текущей валюты
        /// </summary>
        /// <param name="sums"></param>
        /// <param name="expectedSum"></param>
        /// <returns></returns>
        public static Decimal[] CurrencySpecificDistributeUniformly(Decimal[] sums, Decimal expectedSum)
        {
            return MoneyUtils.DistributeUniformly(sums, expectedSum, CurrentCurrencyFractionalPartLength);
        }

        /// <summary>
        /// Проверяет, является указанное число допустимым денежным значением с учётом настроек текущей валюты.
        /// </summary>
        /// <param name="value">Значение, которое требуется проверить на пригодность к использованию в качестве денежной суммы.</param>        
        public static bool IsValidMoneyValue(this decimal value)
        {
            // TODO: возможно, стоит добавить проверки на верхнюю и нижнюю границы
            return value.CurrencySpecificMoneyRound() - value == 0;
        }

        public static bool IsValidMoneyValue(this decimal value, ICurrency currency)
        {
            return CurrencySpecificMoneyRound(value, currency) - value == 0;
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="money"/> в строку с учётом настроек текущей валюты.
        /// Учитываются настройки <see cref="Resto.Framework.Common.Currency.ICurrency.ShowCurrency"/> и <see cref="Resto.Framework.Common.Currency.ICurrency.ShowFractionalPart"/>
        /// </summary>
        /// <param name="money">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="money"/> с учётом настроек текущей валюты.
        /// </returns>
        public static string MoneyToString(this decimal money)
        {
            return money.MoneyToString((bool?)null, null);
        }

        public static string MoneyToString(this decimal money, ICurrency currency)
        {
            return money.MoneyToString(currency, null, null);
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="money"/> в строку
        /// с учётом параметра <paramref name="showCurrency"/>.
        /// </summary>
        /// <param name="money">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <param name="showCurrency">
        /// Параметр, определяющий нужно ли использовать символ текущей валюты (<see cref="Resto.Framework.Common.Currency.ICurrency.ShortNameForGui"/>):
        /// <list type="table">
        ///     <listheader>
        ///         <term>Значение</term>
        ///         <description>Описание</description>
        ///     </listheader>
        ///     <item>
        ///         <term><c>true</c></term>
        ///         <description>Символ валюты используется</description>
        ///     </item>
        ///     <item>
        ///         <term><c>false</c></term>
        ///         <description>Символ валюты не используется</description>
        ///     </item>
        ///     <item>
        ///         <term><c>null</c></term>
        ///         <description>Использование символа валюты определяется настройкой <see cref="Resto.Framework.Common.Currency.ICurrency.ShowCurrency"/> текущей валюты</description>
        ///     </item>
        /// </list>
        /// </param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="money"/> с учётом переданного параметра.
        /// </returns>
        public static string MoneyToString(this decimal money, bool? showCurrency)
        {
            return money.MoneyToString(showCurrency, null);
        }

        public static string MoneyToString(this decimal money, ICurrency currency, bool? showCurrency)
        {
            return money.MoneyToString(currency, showCurrency, null);
        }


        /// <summary>
        /// Преобразует денежную величину <paramref name="money"/> в строку
        /// с учётом параметров <paramref name="showCurrency"/> и <paramref name="showFractionalPart"/>.
        /// </summary>
        /// <param name="money">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <param name="showCurrency">
        /// Параметр, определяющий нужно ли использовать символ текущей валюты (<see cref="Resto.Framework.Common.Currency.ICurrency.ShortNameForGui"/>):
        /// <list type="table">
        ///     <listheader>
        ///         <term>Значение</term>
        ///         <description>Описание</description>
        ///     </listheader>
        ///     <item>
        ///         <term><c>true</c></term>
        ///         <description>Символ валюты используется</description>
        ///     </item>
        ///     <item>
        ///         <term><c>false</c></term>
        ///         <description>Символ валюты не используется</description>
        ///     </item>
        ///     <item>
        ///         <term><c>null</c></term>
        ///         <description>Использование символа валюты определяется настройкой <see cref="Resto.Framework.Common.Currency.ICurrency.ShowCurrency"/> текущей валюты</description>
        ///     </item>
        /// </list>
        /// </param>
        /// <param name="showFractionalPart">
        /// Параметр, определяющий нужно ли округлять денежную величину до целого числа
        /// (актуален только для валют, в которых есть дробные части основной денежной единицы — копейки, центы и т.д.):
        /// <list type="table">
        ///     <listheader>
        ///         <term>Значение</term>
        ///         <description>Описание</description>
        ///     </listheader>
        ///     <item>
        ///         <term><c>true</c></term>
        ///         <description>Не округлять</description>
        ///     </item>
        ///     <item>
        ///         <term><c>false</c></term>
        ///         <description>Округлять до целого числа</description>
        ///     </item>
        ///     <item>
        ///         <term><c>null</c></term>
        ///         <description>Необходимость округления определяется настройкой <see cref="Resto.Framework.Common.Currency.ICurrency.ShowFractionalPart"/> текущей валюты</description>
        ///     </item>
        /// </list>
        /// </param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="money"/> с учётом переданных параметров.
        /// </returns>
        public static string MoneyToString(this decimal money, bool? showCurrency, bool? showFractionalPart)
        {
            return MoneyToString(money, CurrencyProvider.Currency, showCurrency, showFractionalPart);
        }

        public static string MoneyToString(this decimal money, ICurrency currency, bool? showCurrency, bool? showFractionalPart)
        {
            var fractionalPartLength = showFractionalPart ?? currency.ShowFractionalPart
                                           ? currency.FractionalPartLength()
                                           : Math.Min(currency.FractionalPartLength(), 0);

            return (showCurrency ?? currency.ShowCurrency) && !currency.ShortNameForGui.IsNullOrEmptyOrWhiteSpace()
                       ? money.MoneyToString(fractionalPartLength, currency.ShortNameForGui, currency.ShowCurrencyAfterSum)
                       : money.MoneyToString(fractionalPartLength);            
        }

        /// <summary>
        /// Возвращает строковое представление денежной величины.
        /// </summary>
        /// <param name="money">Числовое значение денежной величины.</param>
        /// <returns>Строковое представление денежной величины.</returns>
        /// <example>
        /// Пример возвращаемого значения (для величины 146.20 рублей):
        /// 146 руб. 20 коп.
        /// 
        /// Пример возвращаемого значения (для величины 146 рублей):
        /// 146 руб. 00 коп.
        /// 
        /// Пример возвращаемого значения (для величины 146 драм):
        /// 146 драм.
        /// </example>
        public static string MoneyToStringFull(this decimal money)
        {
            return MoneyToStringFull(money, CurrencyProvider.Currency);
        }

        public static string MoneyToStringFull(this decimal money, ICurrency currency)
        {
            var valueOfMainCurrencyUnit = Math.Floor(money);

            if (currency.FractionalPartLength() > 0)
            {
                var valueOfAdditionalCurrencyUnit = (int)((money - valueOfMainCurrencyUnit) * (decimal)Math.Pow(10, currency.FractionalPartLength()));

                // Определить формат для вывода числа, представляющего количество монет валюты (дробная часть денежной величины).
                // Это число должно быть целым и содержать столько же разрядов, как и длина дробной части валюты.
                var additionalCurrencyFormat = "D" + currency.FractionalPartLength();
                var valueOfAdditionalCurrencyUnitString = valueOfAdditionalCurrencyUnit.ToString(additionalCurrencyFormat);
                return string.Format("{0} {1} {2} {3}",
                    valueOfMainCurrencyUnit,
                    currency.ShortName,
                    valueOfAdditionalCurrencyUnitString,
                    currency.CentName);

            }
            return string.Format("{0} {1}", valueOfMainCurrencyUnit, CurrencyProvider.Currency.ShortName);            
        }

        /// <summary>
        /// Преобразует денежную величину <paramref name="money"/> в строку для печати
        /// (с дробной частью, без разделителей групп символов).
        /// </summary>
        /// <param name="money">Денежная величина, котороую нужно преобразовать в строку</param>
        /// <returns>
        /// Строковое представление денежной величины <paramref name="money"/> для печати
        /// (с дробной частью, без разделителей групп символов).
        /// </returns>
        public static string MoneyToStringForPrint(this decimal money)
        {
            return money.MoneyToStringForPrint(CurrentCurrencyFractionalPartLength);
        }

        public static string MoneyToStringForPrint(this decimal money, ICurrency currency)
        {
            return money.MoneyToStringForPrint(currency.FractionalPartLength());
        }

        /// <summary>
        /// Преобразует число в строку денежного представления.
        /// Пример: 30 руб. 50 коп
        /// </summary>
        public static string MoneyToShortString(this decimal value)
        {
            return MoneyToShortString(value, CurrencyProvider.Currency);
        }

        public static string MoneyToShortString(this decimal value, ICurrency currency)
        {
            var n = (long)value;
            return string.Format(@"{0} {1} {2:00} {3}", n,
                currency.ShortName,
                GetReminder(value),
                currency.CentName);            
        }

        /// <summary>
        /// Преобразует число в строку денежного представления прописью.
        /// </summary>
        /// <param name="val">Значение</param>
        /// <param name="male">Род валюты.</param>
        /// <param name="seniorOne">Наименование типа "один рубль"</param>
        /// <param name="seniorTwo">Наименование типа "два рубля"</param>
        /// <param name="seniorFive">Наименование типа "пять рублей"</param>
        /// <param name="juniorOne">Наименование типа "одна копейка"</param>
        /// <param name="juniorTwo">Наименование типа "две копейки"</param>
        /// <param name="juniorFive">Наименование типа "пять копеек"</param>
        /// <returns></returns>
        public static string MoneyToString(this decimal val, bool male,
            string seniorOne, string seniorTwo, string seniorFive,
            string juniorOne, string juniorTwo, string juniorFive)
        {
            var minus = false;
            if (val < 0) { val = -val; minus = true; }

            var remainder = GetReminder(val);
            var n = (long)val;

            var r = new StringBuilder();

            //if (0 == n) r.Append("0 ");
            if (0 == n) r.Append(CurrencyResources.CurrencyConverterZero);
            r.Append(n % 1000 != 0 ? MoneyToString(n, male, seniorOne, seniorTwo, seniorFive) : seniorFive);

            n /= 1000;

            r.Insert(0, MoneyToString(n, false, CurrencyResources.CurrencyConverterThousand1, CurrencyResources.CurrencyConverterThousand2, CurrencyResources.CurrencyConverterThousand3));
            n /= 1000;

            r.Insert(0, MoneyToString(n, true, CurrencyResources.CurrencyConverterMillion1, CurrencyResources.CurrencyConverterMillion2, CurrencyResources.CurrencyConverterMillion3));
            n /= 1000;

            r.Insert(0, MoneyToString(n, true, CurrencyResources.CurrencyConverterBillion1, CurrencyResources.CurrencyConverterBillion2, CurrencyResources.CurrencyConverterBillion3));
            n /= 1000;

            r.Insert(0, MoneyToString(n, true, CurrencyResources.CurrencyConverterTrillion1, CurrencyResources.CurrencyConverterTrillion2, CurrencyResources.CurrencyConverterTrillion3));
            n /= 1000;

            r.Insert(0, MoneyToString(n, true, CurrencyResources.CurrencyConverterTrilliard1, CurrencyResources.CurrencyConverterTrilliard2, CurrencyResources.CurrencyConverterTrilliard3));
            if (minus) r.Insert(0, CurrencyResources.CurrencyConverterMinus);

            //r.Append(remainder.ToString("00 "));
            //r.Append(CurrencyNumber.Case(remainder, juniorOne, juniorTwo, juniorFive));

            if (!String.IsNullOrEmpty(juniorOne) && !String.IsNullOrEmpty(juniorTwo) &&
                !String.IsNullOrEmpty(juniorFive))
            {
                if (r[r.Length - 1] != ' ')
                {
                    r.Append(" ");
                }
                r.Append(remainder.ToString("00 "));
                r.Append(Case(remainder, juniorOne, juniorTwo, juniorFive));
            }

            //Делаем первую букву заглавной
            r[0] = char.ToUpper(r[0]);

            return r.ToString();
        }


        /// <summary>
        /// Преобразует число в строку денежного представления прописью.
        /// </summary>
        /// <param name="val">Значение</param>
        /// <param name="male">Род</param>
        /// <param name="one">Наименование типа "один тугрик"</param>
        /// <param name="two">Наименование типа "два тугрика"</param>
        /// <param name="five">Наименование типа "пять тугриков"</param>
        /// <returns></returns>
        public static string MoneyToString(this long val, bool male, string one, string two, string five)
        {
            string[] frac20 =
            {
                "", CurrencyResources.CurrencyNumber1, CurrencyResources.CurrencyNumber2, CurrencyResources.CurrencyNumber3, CurrencyResources.CurrencyNumber4, 
                CurrencyResources.CurrencyNumber5, CurrencyResources.CurrencyNumber6, CurrencyResources.CurrencyNumber7, CurrencyResources.CurrencyNumber8, 
                CurrencyResources.CurrencyNumber9, CurrencyResources.CurrencyNumber10i, CurrencyResources.CurrencyNumber11, CurrencyResources.CurrencyNumber12, 
                CurrencyResources.CurrencyNumber13, CurrencyResources.CurrencyNumber14, CurrencyResources.CurrencyNumber15, CurrencyResources.CurrencyNumber16, 
                CurrencyResources.CurrencyNumber17, CurrencyResources.CurrencyNumber18, CurrencyResources.CurrencyNumber19
            };

            var num = val % 1000;
            if (0 == num) return "";
            if (num < 0) throw new ArgumentOutOfRangeException("val", CurrencyResources.CurrencyNumberParemeterCantBeNegative);
            if (!male)
            {
                frac20[1] = CurrencyResources.CurrencyNumberOneFem;
                frac20[2] = CurrencyResources.CurrencyNumberTwoFem;
            }

            var r = new StringBuilder(hunds[num / 100]);

            if (num % 100 < 20)
            {
                r.Append(frac20[num % 100]);
            }
            else
            {
                r.Append(tens[num % 100 / 10]);
                r.Append(frac20[num % 10]);
            }

            r.Append(Case(num, one, two, five));

            if (r.Length != 0) r.Append(" ");
            return r.ToString();
        }

        private static long GetReminder(decimal val)
        {
            var n = (long)val;
            return (long)((val - n + (decimal)0.005) * 100);
        }

        private static readonly string[] hunds =
        {
            "", CurrencyResources.CurrencyNumber100, CurrencyResources.CurrencyNumber200, CurrencyResources.CurrencyNumber300, 
            CurrencyResources.CurrencyNumber400, CurrencyResources.CurrencyNumber500, CurrencyResources.CurrencyNumber600, 
            CurrencyResources.CurrencyNumber700, CurrencyResources.CurrencyNumber800, CurrencyResources.CurrencyNumber900
        };

        private static readonly string[] tens =
        {
            "", CurrencyResources.CurrencyNumber10, CurrencyResources.CurrencyNumber20, CurrencyResources.CurrencyNumber30, 
            CurrencyResources.CurrencyNumber40, CurrencyResources.CurrencyNumber50, CurrencyResources.CurrencyNumber60, 
            CurrencyResources.CurrencyNumber70, CurrencyResources.CurrencyNumber80, CurrencyResources.CurrencyNumber90
        };

        private static string Case(long val, string one, string two, string five)
        {
            var t = (val % 100 > 20) ? val % 10 : val % 20;

            switch (t)
            {
                case 1: return one;
                case 2:
                case 3:
                case 4: return two;
                default: return five;
            }
        }
    }
}
