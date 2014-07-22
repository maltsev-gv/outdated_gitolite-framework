// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{    
    /// <summary>
    /// Тип данных для элемента <see cref="RestoTextEdit"/>
    /// </summary>
    public enum DataType
    {
        /// <summary>
        /// Обычный текст
        /// </summary>
        /// 
        Text,       

        /// <summary>
        /// Количество чего-либо (decimal, 3 знака после запятой)
        /// </summary>
        Amount,     

        /// <summary>
        /// Денежная сумма (decimal, 2 знака после запятой)
        /// </summary>
        /// 
        Sum,

        /// <summary>
        /// Целое
        /// </summary>
        Integer, 

        /// <summary>
        /// Дробное 
        /// </summary>
        Decimal,     

        /// <summary>
        /// Температура, вес и т.д. (особое использование)
        /// </summary>
        AmountSpecial
    }
}