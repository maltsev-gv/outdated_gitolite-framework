using System;
using System.Diagnostics;
using System.Text;
using JetBrains.Annotations;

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
        public static BarCode CreateLinearBarCode([NotNull] string data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            if (String.IsNullOrEmpty(data))
                throw new ArgumentException("data");
            
            if (Ean13BarCode.Validate(data))
                return new Ean13BarCode(data);

            return new BarCode(data);
        }

        /// <summary>
        /// Генерим внутренний iiko-код (первая цифра - 2)
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static Ean13BarCode GenerateOrderBarcode(string data)
        {
            return GenerateInternalBarcode((short)RestoBarCodeType.ORDER, data);
        }

        /// <summary>
        /// Генерим строку штрихкода формата EAN-13
        /// </summary>
        /// <param name="secondNum">Вторая цифра</param>
        /// <param name="data">Данные штрихкода</param>
        /// <returns>Строка, по которой можно получить штрихкод из фабрики штрихкодов</returns>
        public static Ean13BarCode GenerateInternalBarcode(int secondNum, string data)
        {
            var result = new StringBuilder()
                .Append(BarCodeInfo.InnerEAN13Prefix)
                .Append(secondNum)
                .Append(new string('0', 10 - data.Length))
                .Append(data);
            result.Append(CalcEan13ControlSum(result.ToString()));     // Контрольная сумма

            if (!Ean13BarCode.Validate(result.ToString()))
                throw new InvalidOperationException();

            return new Ean13BarCode(result.ToString());
        }

        /// <summary>
        /// Подсчитать контрольную сумму штрихкода EAN13
        /// </summary>
        /// <param name="data">Строка данных длиной 12 символов</param>
        /// <returns>Контрольная сумма</returns>
        private static int CalcEan13ControlSum(string data)
        {
            Debug.Assert(data != null && data.Length == 12);
            int checkSum = 0;
            for (int index = 0; index < 12; index++)
            {
                Debug.Assert(Char.IsDigit(data[index]));
                checkSum += Int32.Parse(data[index].ToString()) * (((index + 1) % 2 == 0) ? 3 : 1);
            }
            return (checkSum / 10 + (checkSum % 10 != 0 ? 1 : 0)) * 10 - checkSum;
        }

    }
}
