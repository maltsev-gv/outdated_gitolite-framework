using System;
using System.Text;

namespace Resto.Framework.Text
{
    /// <summary>
    /// ArmSCII8Encoding class. Преобразовать Unicode символы в последовательность байтов в 
    /// армянской кодировке ArmSCII-8
    /// </summary>
    public class ArmSCII8Encoding : Encoding
    {
        internal static readonly string Name = "ArmSCII-8";

        #region System.Text.Encoding methods

        public override string EncodingName
        {
            get
            {
                return Name;
            }
        }

        public override bool IsSingleByte
        {
            get
            {
                return true;
            }
        }        
        /// <summary>
        /// Вернуть количество байт необходимых для кодирования последовательности символов
        /// </summary>
        /// <param name="chars">Массив символов для кодирования.</param>
        /// <param name="index">Стартовый индекс в массиве символов с коротого начинать кодирование.</param>
        /// <param name="count">Количество символов для кодирования.</param>
        /// <returns>Число байт требуемое для кодирования указанной последовательности символов.</returns>
        /// <exception cref="ArgumentNullException">Если массив символов нулевая ссылка</exception>
        /// <exception cref="ArgumentOutOfRangeException">Если index или count меньше нуля,
        /// или index и count не описывают допустимый диапазон символов
        /// </exception>
        public override int GetByteCount(char[] chars, int index, int count)
        {
            if (chars == null)
                throw new ArgumentNullException("Null arrays specified");
            if (index < 0)
                throw new ArgumentOutOfRangeException("index", index, "Invalid value specified");
            if (count < 0)
                throw new ArgumentOutOfRangeException("count", count, "Invalid value specified");
            if (index + count > chars.Length)
                throw new ArgumentOutOfRangeException("index + count > chars.Length", index + count, "Invalid index and count specified");
            return count;
        }

        /// <summary>
        /// Преобразовать последовательность массив Unicode символов в байтовый массив 
        /// </summary>
        /// <param name="chars">Символьный массив.</param>
        /// <param name="charIndex">Начальный индекс символьного массива.</param>
        /// <param name="charCount">Количество символов для кодировки.</param>
        /// <param name="bytes">Байтовый массив принимающий результат</param>
        /// <param name="byteIndex">Стартовый индекс байтового массива с которого будет храниться результат кодировки.</param>
        /// <returns>Число байтов записанных в байтовый массив.</returns>
        /// <exception cref="ArgumentException">
        /// Байтовый массив содержит недостаточное количество памяти для хранения результата
        /// </exception>
        /// <exception cref="ArgumentNullException">В качестве массива указан null</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// charIndex, charCount или byteIndex меньше нуля, или charIndex и charCount не определяют
        /// допустимую последовательность
        /// </exception>
        public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex)
        {
            if (chars == null)
                throw new ArgumentNullException("Null char arrays specified");
            if (bytes == null)
                throw new ArgumentNullException("Null bytes arrays specified");
            if (charIndex < 0)
                throw new ArgumentOutOfRangeException("charIndex", charIndex, "Invalid value specified");
            if (charCount < 0)
                throw new ArgumentOutOfRangeException("charCount", charCount, "Invalid value specified");
            if (charIndex + charCount > chars.Length)
                throw new ArgumentOutOfRangeException("charIndex + charCount > chars.Length", charIndex + charCount, "Invalid charIndex and charCount specified");

            int bytesCount = GetByteCount(chars, charIndex, charCount);
            if (byteIndex + bytesCount < bytes.Length)
                throw new ArgumentOutOfRangeException("byteIndex + bytesCount > bytes.Length", byteIndex + bytesCount, "Invalid byteIndex and byteCount specified");

            int byteCurIndex = byteIndex;
            for (int index = charIndex; index < charIndex + charCount; index++)
            {
                bytes[byteCurIndex++] = ArmSCII8Encoding.ConvertCharToByte((int)chars[index]);
            }
            return bytesCount;
        }

        /// <summary>
        /// Вернуть максимальное число байт необходимое для конвертации указанного числа символов
        /// </summary>
        /// <param name="charCount">Число символов для конвертации.</param>
        /// <returns>Максимальное число байт необходимое для конвертации.</returns>
        public override int GetMaxByteCount(int charCount)
        {
            return charCount;
        }

        /// <summary>
        /// Вернуть число символов которые получаться после декодирования байтового массива
        /// </summary>
        /// <param name="bytes">Байтовый массив для декодирования.</param>
        /// <param name="index">Начальный индекс массива.</param>
        /// <param name="count">Число байт для декодирования.</param>
        /// <returns>Число символов получившихся после декодирования.</returns>
        /// <exception cref="ArgumentNullException">Если bytes - нулевая ссылка</exception>
        /// <exception cref="ArgumentOutOfRangeException">index или count мееньше нуля,
        /// или index и count не определяют допустимую последовательность.
        /// </exception>
        public override int GetCharCount(byte[] bytes, int index, int count)
        {
            if (bytes == null)
                throw new ArgumentNullException("Null arrays specified");
            if (index < 0)
                throw new ArgumentOutOfRangeException("index", index, "Invalid value specified");
            if (count < 0)
                throw new ArgumentOutOfRangeException("count", count, "Invalid value specified");
            if (index + count > bytes.Length)
                throw new ArgumentOutOfRangeException("index + count > chars.Length", index + count, "Invalid index and count specified");
            return count;
        }

        /// <summary>
        /// Преобразовать последовательность байт в массив символов
        /// </summary>
        /// <param name="bytes">Байтовый массив для декодирования.</param>
        /// <param name="byteIndex">Начальный индекс байтового массива.</param>
        /// <param name="byteCount">Число байт для декодирования.</param>
        /// <param name="chars">Массив символов для хранения результатов декодирования.</param>
        /// <param name="charIndex">Начальный индекс символьного массива.</param>
        /// <returns>Число символов записанных в символьный массив.</returns>
        /// <exception cref="ArgumentException">
        /// chars не содержит достаточного количества памяти для хранения результата
        /// </exception>
        /// <exception cref="ArgumentNullException">Либо chars либо bytes - нулевая ссылка</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// byteIndex, byteCount или charIndex меньше нуля, или byteIndex и byteCount не определяют валидную последовательность.
        /// </exception>
        public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
        {
            if (chars == null)
                throw new ArgumentNullException("Null char arrays specified");
            if (bytes == null)
                throw new ArgumentNullException("Null bytes arrays specified");
            if (byteIndex < 0)
                throw new ArgumentOutOfRangeException("byteIndex", byteIndex, "Invalid value specified");
            if (byteCount < 0)
                throw new ArgumentOutOfRangeException("byteCount", byteCount, "Invalid value specified");
            if (byteIndex + byteCount > chars.Length)
                throw new ArgumentOutOfRangeException("byteIndex + byteCount > chars.Length", byteIndex + byteCount, "Invalid byteIndex and byteCount specified");

            int charCount = GetCharCount(bytes, byteIndex, byteCount);
            if (charIndex + charCount < chars.Length)
                throw new ArgumentOutOfRangeException("charIndex + charCount > chars.Length", charIndex + charCount, "Invalid charIndex and charCount specified");

            int charCurIndex = charIndex;
            for (int index = byteIndex; index < byteIndex + byteCount; index++)
            {
                chars[charCurIndex++] = ArmSCII8Encoding.ConvertByteToChar(bytes[index]);
            }
            return charCount;
        }

        /// <summary>
        /// Вернуть максимальное число символов необходимое для конвертации указанного числа байт
        /// </summary>
        /// <param name="byteCount">Число байт для конвертации.</param>
        /// <returns>Максимальное число симолов необходимое для конвертации.</returns>
        public override int GetMaxCharCount(int byteCount)
        {
            return byteCount;
        }
        public override Decoder GetDecoder()
        {
            return new ArmSCII8Decoder(this);
        }
        public override Encoder GetEncoder()
        {
            return new ArmSCII8Encoder(this);
        }
        #endregion

        internal class ArmSCII8Encoder : Encoder
        {
            private readonly Encoding _encoding = null;
            internal ArmSCII8Encoder(ArmSCII8Encoding encoding)
            {
                this._encoding = encoding;
            }
            public override int GetByteCount(char[] chars, int index, int count, bool flush)
            {
                return this._encoding.GetByteCount(chars, index, count);
            }
            public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush)
            {
                return this._encoding.GetBytes(chars, charIndex, charCount, bytes, byteIndex);
            }
        }
        internal class ArmSCII8Decoder : Decoder
        {
            private readonly Encoding _encoding = null;
            internal ArmSCII8Decoder(ArmSCII8Encoding encoding)
            {
                this._encoding = encoding;
            }
            public override int GetCharCount(byte[] chars, int index, int count)
            {
                return this._encoding.GetCharCount(chars, index, count);
            }
            public override int GetChars(byte[] chars, int charIndex, int charCount, char[] bytes, int byteIndex)
            {
                return this._encoding.GetChars(chars, charIndex, charCount, bytes, byteIndex);
            }
        }

        /// <summary>
        /// Преобразовать unicode-символ в armScii-8 байт 
        /// </summary>
        /// <param name="symbol">unicode-символ</param>
        /// <returns>armScii-8 байт </returns>
        private static byte ConvertCharToByte(int symbol)
        {
            byte result = 0x3F; // ?
            //
            // Стандартные символы 
            //
            // Если ASCII подмножество то без изменений 
            if (symbol <= 127)
                result = (byte)symbol;
            // Section sign 
            else if (symbol == 0x00A7)
                result = 0xA2;
            // Dagger 
            else if (symbol == 0x2020)
                result = 0x85;
            // Double Dagger 
            else if (symbol == 0x2021)
                result = 0x86;
            // Per mile sign
            else if (symbol == 0x2030)
                result = 0x88;
            // открывающие двойные кавычки
            else if (symbol == 0x00AB)
                result = 0xA7;
            // закрывающие двойные кавычки
            else if (symbol == 0x00BB)
                result = 0xA6;
            // двойные нижние кавычки
            else if (symbol == 0x201E)
                result = 0x83;
            // многоточие 
            else if (symbol == 0x2026)
                result = 0x84;

            //
            // Армянские символы
            //
            // Проверяем Uppercase буквы
            else if (symbol >= 0x0531 && symbol <= 0x0556)
                result = (byte)((symbol - 0x0531) * 2 + 0xB2);
            // Проверяем lowercase буквы 
            else if (symbol >= 0x0561 && symbol <= 0x0586)
                result = (byte)((symbol - 0x0561) * 2 + 0xB3);
            // Armenian small ligature ECH YIWIN
            else if (symbol == 0x0587)
                result = 0xA8;
            // apostrophe
            else if (symbol == 0x0559)
                result = 0x90;
            else if (symbol == 0x055A)
                result = 0x91;
            else if (symbol == 0x055B)
                result = 0xAF;
            else if (symbol == 0x055C)
                result = 0xB0;
            else if (symbol == 0x055E)
                result = 0xB1;
            else if (symbol == 0x055F)
                result = 0xAA;
            else if (symbol == 0x0589)
                result = 0xA3;
            else if (symbol == 0x058A)
                result = 0xAC;
            return result;
        }

        /// <summary>
        /// Преобразовать unicode-символ в armScii-8 байт 
        /// </summary>
        /// <param name="symbol">unicode-символ</param>
        /// <returns>armScii-8 байт </returns>
        private static char ConvertByteToChar(byte symbol)
        {
            int result = 0x3F;

            //
            // Стандартные символы 
            //
            // Если ASCII подмножество то без изменений 
            if (symbol <= 127)
                result = (char)symbol;
            // Section sign 
            else if (symbol == 0xA2)
                result = 0x00A7;
            // Dagger 
            else if (symbol == 0x85)
                result = 0x2020;
            // Double Dagger 
            else if (symbol == 0x86)
                result = 0x2021;
            // Per mile sign
            else if (symbol == 0x88)
                result = 0x2030;
            // открывающие двойные кавычки
            else if (symbol == 0xA7)
                result = 0x00AB;
            // закрывающие двойные кавычки
            else if (symbol == 0xA6)
                result = 0x00BB;
            // двойные нижние кавычки
            else if (symbol == 0x83)
                result = 0x201E;
            // многоточие 
            else if (symbol == 0x84)
                result = 0x2026;
            //
            // Армянские символы
            //
            // Проверяем Uppercase буквы
            else if (symbol >= 0xB2 && symbol <= 0xFD)
            {
                result = 0x0531 + (symbol - 0xB2) / 2 + (((symbol - 0xB2) % 2) == 0 ? 0 : 0x30);
            }
            // Armenian small ligature ECH YIWIN
            else if (symbol == 0xA8)
                result = 0x0587;
            // apostrophe
            else if (symbol == 0x90)
                result = 0x0559;
            else if (symbol == 0x91)
                result = 0x055A;
            else if (symbol == 0xAF)
                result = 0x055B;
            else if (symbol == 0xB0)
                result = 0x055C;
            else if (symbol == 0xB1)
                result = 0x055E;
            else if (symbol == 0xAA)
                result = 0x055F;
            else if (symbol == 0xA3)
                result = 0x0589;
            else if (symbol == 0xAC)
                result = 0x058A;

            return (char)result;
        }
    }
}
