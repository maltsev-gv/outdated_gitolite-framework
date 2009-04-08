namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Фабрика штрих-кодов
    /// </summary>
    public static class BarCodeClassFactory
    {
        /// <summary>
        /// Создаем линейный штрих-код
        /// </summary>
        /// <param name="data">Строка, содержащая данные кода</param>
        /// <returns>Штрих-код определенного вида или null,
        /// если он не удовлетворяет никакому формату</returns>
        public static LinearBarCode CreateLinearBarCode(string data)
        {
            LinearBarCode code = null;

            if (data.Length == 12)
            {
                code = new UPCABarCode(data);
            }
            else if (data.Length == 13)
            {
                code = new EAN13BarCode(data);
            }

            return code != null && code.IsValid ? code : null;
        }
    }
}
