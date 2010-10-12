namespace Resto.Framework.WpfCommon.Converters
{
    /// <summary>
    /// Формат отображения денежной суммы
    /// </summary>
    public enum MoneyDisplayFormat
    {
        /// <summary>
        /// Определяется настройками текущей валюты
        /// </summary>
        SettingsDefined,

        /// <summary>
        /// Обязательно выводить символ валюты вне зависимости от настроек
        /// </summary>
        CurrencyRequired,

        /// <summary>
        /// Выводить только число, без символа валюты, вне зависимости от настроек
        /// </summary>
        NumbersOnly,

        /// <summary>
        /// Обязательно выводить дробную часть суммы вне зависимости от настроек
        /// </summary>
        FractionalPartRequired,

        /// <summary>
        /// Обязательно округлять сумму до целого вне зависимости от настроек
        /// </summary>
        RoundToInteger,

        /// <summary>
        /// Обязательно выводить символ валюты и дробную часть суммы вне зависимости от настроек
        /// </summary>
        CurrencyAndFractionalPartRequired,

        /// <summary>
        /// Обязательно выводить символ валюты и округлять сумму до целого вне зависимости от настроек
        /// </summary>
        CurrencyRequiredRoundToInteger,

        /// <summary>
        /// Выводить только число, без символа валюты, и обязательно выводить дробную часть суммы вне зависимости от настроек
        /// </summary>
        NumbersOnlyFractionalPartRequired,

        /// <summary>
        /// Выводить только число, без символа валюты, и округлять сумму до целого вне зависимости от настроек
        /// </summary>
        NumbersOnlyRoundToInteger
    }
}
