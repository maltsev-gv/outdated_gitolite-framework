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

            switch (data.Length)
            {
                case BarCodeInfo.UPCALength:
                    code = new UPCABarCode();
                    break;
                case BarCodeInfo.EAN13Length:
                    code = new EAN13BarCode();
                    break;
                case BarCodeInfo.Code11Length:
                    code = new Code11BarCode();
                    break;
                case BarCodeInfo.EAN8Length:
                    code = new EAN8BarCode();
                    break;
                default:
                    return null;
            }

            code.SetData(data);

            return code.IsValid ? code : null;
        }
    }
}
