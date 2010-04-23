using System.Text;

namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Создаем штрих-код для iiko
    /// </summary>
    public static class RestoBarCodeGenerator
    {
        /// <summary>
        /// Генерим строку штрих-кода формата EAN-13
        /// </summary>
        /// <param name="country">Код страны (должен быть = "2")</param>
        /// <param name="type">Тип iiko-кода</param>
        /// <param name="data">Данные штрих-кода</param>
        /// <returns>Строка, по которой можно получить штрих-код из фабрики штрих-кодов</returns>
        public static string Generate(string country, RestoBarCodeType type, string data)
        {
            return Generate(country, (short)type, data);
        }

        /// <summary>
        /// Генерим внутренний iiko-код (первая цифра - 2)
        /// </summary>
        /// <param name="type"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string GenerateRestoCode(RestoBarCodeType type, string data)
        {
            return Generate(new string(BarCodeInfo.InnerEAN13Prefix, 1), type, data);
        }

        /// <summary>
        /// Генерим внутренний iiko-код (первая цифра - 2)
        /// </summary>
        /// <param name="secondNum">вторая цифра</param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string GenerateRestoCode(int secondNum, string data)
        {
            return Generate(new string(BarCodeInfo.InnerEAN13Prefix, 1), secondNum, data);
        }

        /// <summary>
        /// Генерим строку штрих-кода формата EAN-13
        /// </summary>
        /// <param name="country">Код страны (должен быть = "2")</param>
        /// <param name="secondNum">Вторая цифра</param>
        /// <param name="data">Данные штрих-кода</param>
        /// <returns>Строка, по которой можно получить штрих-код из фабрики штрих-кодов</returns>
        public static string Generate(string country, int secondNum, string data)
        {
            var result = new StringBuilder(BarCodeInfo.EAN13Length);

            result.Append(country);
            result.Append(secondNum);
            result.Append(new string('0', 10 - data.Length));
            result.Append(data);
            result.Append(RestoBarCodeGenerator.CalcEan13ControlSum(result.ToString()));     // Контрольная сумма
            
            return result.ToString();
        }

        /// <summary>
        /// Подсчитать контрольную сумму штрих кода EAN13
        /// </summary>
        /// <param name="data">Строка данных длиной 12 символов</param>
        /// <returns>Контрольная сумма</returns>
        private static int CalcEan13ControlSum(string data)
        {
            System.Diagnostics.Debug.Assert(data != null && data.Length == 12);
            int checkSum = 0;
            for (int index = 0; index < 12; index++)
            {
                System.Diagnostics.Debug.Assert(System.Char.IsDigit(data[index]));
                checkSum += int.Parse(data[index].ToString()) * (((index + 1) % 2 == 0) ? 3 : 1);
            }
            return (checkSum / 10 + (checkSum % 10 != 0 ? 1 : 0)) * 10 - checkSum;
        }
    }
}
