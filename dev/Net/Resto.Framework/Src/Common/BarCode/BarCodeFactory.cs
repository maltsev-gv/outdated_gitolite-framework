namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Фабрика штрихкодов
    /// </summary>
    public static class BarCodeFactory
    {
        /// <summary>
        /// Создаем линейный штрихкод
        /// </summary>
        /// <param name="data">Строка, содержащая данные кода</param>
        /// <returns>Штрихкод определенного вида или null,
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
            else if (data.Length == BarCodeInfo.Code11Length)
            {
                code = new Code11BarCode();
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
