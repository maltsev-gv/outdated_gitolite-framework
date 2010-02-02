namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Фабрика штрих-кодов
    /// </summary>
    public static class BarCodeFactory
    {
        /// <summary>
        /// Создаем линейный штрих-код
        /// </summary>
        /// <param name="data">Строка, содержащая данные кода</param>
        /// <returns>Штрих-код определенного вида или null,
        /// если он не удовлетворяет никакому формату</returns>
        public static LinearBarCode CreateLinearBarCode(string data)
        {
            LinearBarCode code;

            if (data.Length == BarCodeInfo.UPCALength)
            {
                code = new UPCABarCode();
            }
            else if (data.Length == BarCodeInfo.EAN13Length)
            {
                code = new EAN13BarCode();
            }
            else
            {
                code = new EAN8BarCode();
            }

            code.SetData(data);

            return code.IsValid ? code : null;
        }
    }
}
