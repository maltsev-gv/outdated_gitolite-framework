using System;
using System.Text;

namespace Resto.Framework.Text
{
    public class ArmSCII8Encoding : Encoding
    {
        #region const

        public const string Name = "ArmSCII-8";

        #endregion

        #region System.Text.Encoding methods

        public override string EncodingName
        {
            get { return GetName(); }
        }

        public override bool IsSingleByte
        {
            get { return true; }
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
                throw new ArgumentOutOfRangeException("index + count > chars.Length", index + count,
                                                      "Invalid index and count specified");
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
                throw new ArgumentOutOfRangeException("charIndex + charCount > chars.Length", charIndex + charCount,
                                                      "Invalid charIndex and charCount specified");

            var bytesCount = GetByteCount(chars, charIndex, charCount);
            if (byteIndex + bytesCount < bytes.Length)
                throw new ArgumentOutOfRangeException("byteIndex + bytesCount > bytes.Length", byteIndex + bytesCount,
                                                      "Invalid byteIndex and byteCount specified");

            var byteCurIndex = byteIndex;
            for (int index = charIndex; index < charIndex + charCount; index++)
            {
                bytes[byteCurIndex++] = ConvertCharToByte(chars[index]);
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
                throw new ArgumentOutOfRangeException("index + count > chars.Length", index + count,
                                                      "Invalid index and count specified");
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
                throw new ArgumentOutOfRangeException("byteIndex + byteCount > chars.Length", byteIndex + byteCount,
                                                      "Invalid byteIndex and byteCount specified");

            var charCount = GetCharCount(bytes, byteIndex, byteCount);
            if (charIndex + charCount < chars.Length)
                throw new ArgumentOutOfRangeException("charIndex + charCount > chars.Length", charIndex + charCount,
                                                      "Invalid charIndex and charCount specified");

            var charCurIndex = charIndex;
            for (int index = byteIndex; index < byteIndex + byteCount; index++)
            {
                chars[charCurIndex++] = ConvertByteToChar(bytes[index]);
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

            public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex,
                                         bool flush)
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

        #region Methods

        public virtual string GetName()
        {
            return "ArmSCII-8";
        }

        /// <summary>
        /// Преобразовать Unicode-символ в символ в кодовой странице ArmSCII
        /// Таблица замены тестировалась на принтере
        /// Для другой модели принтера, возможно, понадобиться корректировка таблицы 
        /// </summary>
        /// <param name="symbol">Unicode-символ</param>
        /// <returns>символ в кодовой странице ArmSCII </returns>
        protected virtual byte ConvertCharToByte(int symbol)
        {
            // Uppercase chars
            if (symbol >= 0x0531 && symbol <= 0x0556)
                return (byte)((symbol - 0x0531) * 2 + 0xB2);
            // Lowercase chars
            if (symbol >= 0x0561 && symbol <= 0x0586)
                return (byte)((symbol - 0x0561) * 2 + 0xB3);
            switch (symbol)
            {
                case 0x0589: //armfullstop
                    return 0xA3;
                case 0x0029: //armparenright
                    return 0xA4;
                case 0x0028: //armparenleft
                    return 0xA5;
                case 0x00BB: //armquotright
                    return 0xA6;
                case 0x00AB: //armquotleft
                    return 0xA7;
                case 0x2033: //quotation mark
                    return 0x22;
                case 0x2015: //armemdash
                    return 0xA8;
                case 0x2024: //armdot
                    return 0xA9;
                case 0x055D: //armsep
                    return 0xAA;
                case 0x002C: //armcomma
                    return 0xAB;
                case 0x2010: //armendash
                    return 0xAC;
                case 0x00A7: //armsection
                    return 0xA2;
                case 0x2020: //Dagger
                    return 0x85;
                case 0x2021: //Double Dagger 
                    return 0x86;
                case 0x2030: //per mile sign
                    return 0x88;
                case 0x201E: //двойные нижние кавычки
                    return 0x83;
                case 0x2026: //armellipsis 
                    return 0xAE;
                case 0x0587: //armew
                    return 0xA2;
                case 0x0559: //apostrophe (appriximated)
                    return 0x90;
                case 0x055A: //armapostrophe
                    return 0xFE;
                case 0x055B: //armaccent
                    return 0xB0;
                case 0x055C: //armexclam
                    return 0xAF;
                case 0x055E: //armquestion
                    return 0xB1;
                case 0x055F: //armabbrev
                    return 0xAA;
                case 0x058A: //armyentamna
                    return 0xAD;
                case 0x2116: //№ -> N
                    return 0x4E;
                default:
                    if (symbol <= 0x7F)
                        return (byte) symbol;
                    return 0x3F; // print "?" for unknown symbols
            }
        }

        /// <summary>
        /// Преобразовать символ в кодовой странице ArmSCII в Unicode-символ
        /// </summary>
        /// <param name="symbol">символ в кодовой странице ArmSCII</param>
        /// <returns>Unicode-символ</returns>
        protected virtual char ConvertByteToChar(byte symbol)
        {
            switch (symbol)
            {
                case 0xA3: //armfullstop
                    return (char)0x0589;
                case 0xA4: //armparenright
                    return (char)0x0029;
                case 0xA5: //armparenleft
                    return (char)0x0028;
                case 0xA6: //armquotright
                    return (char)0x00BB;
                case 0xA7: //armquotleft
                    return (char)0x00AB;
                case 0xA8: //armemdash
                    return (char)0x2015;
                case 0xA9: //armdot
                    return (char)0x2024;
                case 0xAA: //armsep
                    return (char)0x055D;
                case 0xAB: //armcomma
                    return (char)0x002C;
                case 0xAC: //armendash
                    return (char)0x2010;
                case 0xA2: //armsection
                    return (char)0x00A7;
                case 0x85: //Dagger
                    return (char)0x2020;
                case 0x86: //Double Dagger 
                    return (char)0x2021;
                case 0x88: //per mile sign
                    return (char)0x2030;
                case 0x83: //двойные нижние кавычки
                    return (char)0x201E;
                case 0xAE: //armellipsis 
                    return (char)0x2026;
                case 0xFE: //armapostrophe
                    return (char)0x055A;
                case 0xB0: //armaccent
                    return (char)0x055B;
                case 0xAF: //armexclam
                    return (char)0x055C;
                case 0xB1: //armquestion
                    return (char)0x055E;
                case 0xAD: //armyentamna
                    return (char)0x058A;
                default:
                    if (symbol <= 0x7F)
                        return (char) symbol;
                    if (symbol >= 0xB2 && symbol <= 0xFD)
                        return (char) (0x0531 + (symbol - 0xB2)/2 + (((symbol - 0xB2)%2) == 0 ? 0 : 0x30));
                    return (char)0x3F; // print "?" for unknown symbols
            }
        }

  #endregion
    }


    /// <summary>
    /// ArmSCII8Encoding class. Преобразовать Unicode символы в последовательность байтов в 
    /// армянской кодировке ArmSCII-8
    /// </summary>
    public class ArmSCII8aEncoding : ArmSCII8Encoding
    {
        #region const

        public new const string Name = "ArmSCII-8a";

        #endregion

        #region System.Text.Encoding methods

        public override string EncodingName
        {
            get { return Name; }
        }
        #endregion

        #region Methods

        protected override byte ConvertCharToByte(int symbol)
        {
            switch (symbol)
            {
                case 0x0589: //armfullstop (approximated)
                    return 0x3A;
                case 0x0029: //armparenright
                    return 0x29;
                case 0x0028: //armparenleft
                    return 0x28;
                case 0x00BB: //armquotright
                    return 0xAF;
                case 0x00AB: //armquotleft
                    return 0xAE;
                case 0x2033: //quotation mark (approximated)
                    return 0x22;
                case 0x2015: //armemdash
                    return 0x5F;
                case 0x2024: //armdot
                    return 0x2E;
                case 0x055D: //armsep
                    return 0x60;
                case 0x002C: //armcomma
                    return 0xAB;
                case 0x2010: //armendash
                    return 0x2D;
                case 0x00A7: //armsection
                    return 0x26;
                case 0x2020: //Dagger
                    return 0x85;
                case 0x2021: //Double Dagger 
                    return 0x86;
                case 0x2030: //per mile sign
                    return 0x88;
                case 0x201E: //двойные нижние кавычки
                    return 0x83;
                case 0x2026: //armellipsis 
                    return 0xDE;
                case 0x0587: //armew (approximated)
                    return 0x26;
                case 0x0559: //apostrophe
                    return 0x90;
                case 0x055A: //armapostrophe
                    return 0xFE;
                case 0x055B: //armaccent (approximated)
                    return 0x27;
                case 0x055C: //armexclam (approximated)
                    return 0x7E;
                case 0x055E: //armquestion
                    return 0xDF;
                case 0x058A: //armyentamna
                    return 0xDD;
                default:
                    return base.ConvertCharToByte(symbol);
            }

        }

        protected override char ConvertByteToChar(byte symbol)
        {
            switch (symbol)
            {
                case 0x29: //armparenright
                    return (char)0x0029;
                case 0x28: //armparenleft
                    return (char)0x0028;
                case 0xAF: //armquotright
                    return (char)0x00BB;
                case 0xAE: //armquotleft
                    return (char)0x00AB;
                case 0x5F: //armemdash
                    return (char)0x2015;
                case 0x60: //armsep
                    return (char)0x055D;
                case 0xAB: //armcomma
                    return (char)0x002C;
                case 0x2D: //armendash
                    return (char)0x2010;
                case 0x85: //Dagger
                    return (char)0x2020;
                case 0x86: //Double Dagger 
                    return (char)0x2021;
                case 0x88: //per mile sign
                    return (char)0x2030;
                case 0x83: //двойные нижние кавычки
                    return (char)0x201E;
                case 0xDE: //armellipsis 
                    return (char)0x2026;
                case 0x90: //apostrophe
                    return (char)0x0559;
                case 0xFE: //armapostrophe
                    return (char)0x055A;
                case 0xDF: //armquestion
                    return (char)0x055E;
                case 0xDD: //armyentamna
                    return (char)0x058A;
                default:
                    return base.ConvertByteToChar(symbol);
            }
        }

        #endregion
    }
}

