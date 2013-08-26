using System;
using System.Text;
using System.Collections.Generic;

namespace Resto.Framework.Text
{
    /// <summary>
    /// Arabic864Encoding class. Преобразовать Unicode символы в последовательность байтов в 
    /// арабской кодировке IBM864 (стандартными средствами не работает)
    /// </summary>
    public class Arabic864Encoding : Encoding
    {
        internal static readonly string Name = "Arabic864";

        #region System.Text.Encoding methods

        public override string EncodingName
        {
            get
            {
                return Name;
            }
        }

        public override int CodePage 
        {
            get
            {
                return 864;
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
                throw new ArgumentNullException("chars");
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
                throw new ArgumentNullException("chars");
            if (bytes == null)
                throw new ArgumentNullException("bytes");
            if (charIndex < 0)
                throw new ArgumentOutOfRangeException("charIndex", charIndex, "Invalid value specified");
            if (charCount < 0)
                throw new ArgumentOutOfRangeException("charCount", charCount, "Invalid value specified");
            if (charIndex + charCount > chars.Length)
                throw new ArgumentOutOfRangeException("charIndex + charCount > chars.Length", charIndex + charCount, "Invalid charIndex and charCount specified");

            int bytesCount = GetByteCount(chars, charIndex, charCount);
            if (byteIndex + bytesCount < bytes.Length)
                throw new ArgumentOutOfRangeException("byteIndex + bytesCount > bytes.Length", byteIndex + bytesCount, "Invalid byteIndex and byteCount specified");

            const char leftToRightMark = '\u200E';
            int byteCurIndex = byteIndex;
            int byteStartIndex = byteCurIndex; //индекс "начала" предложения (leftToRightMark)
            int byteEndIndex = -1; //индекс "конца" предложения (leftToRightMark)
            bool isRightToLeft = false;
            for (int index = charIndex; index < charIndex + charCount; index++)
            {
                byte byteRes = ConvertCharToByte(chars[index]);
                if (chars[index] == leftToRightMark)
                {
                    byteStartIndex = byteCurIndex + 1;
                    byteEndIndex = -1;
                }
                else if (byteCurIndex == byteStartIndex) // о направленности судим по первому символу
                {
                    isRightToLeft = byteRes > 127; // не строгое условие арабского символа
                    if (isRightToLeft) 
                    {
                        //найти "конец" предложения, исключая пробелы
                        int lastIndex = charIndex + charCount;
                        for (int i = index; i < lastIndex && chars[i] != leftToRightMark && chars[i] != '\n'; ++i)
                        {
                            if (chars[i] != ' ')
                                byteEndIndex = i;
                        }
                    }
                }
                int bytePos = isRightToLeft && byteEndIndex >= byteCurIndex && byteEndIndex > (byteCurIndex - byteStartIndex)
                            ? byteEndIndex - byteCurIndex + byteStartIndex
                            : byteCurIndex;
                bytes[bytePos] = byteRes;
                ++byteCurIndex;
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
                throw new ArgumentNullException("bytes");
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
                throw new ArgumentNullException("chars");
            if (bytes == null)
                throw new ArgumentNullException("bytes");
            if (byteIndex < 0)
                throw new ArgumentOutOfRangeException("byteIndex", byteIndex, "Invalid value specified");
            if (byteCount < 0)
                throw new ArgumentOutOfRangeException("byteCount", byteCount, "Invalid value specified");
            if (byteIndex + byteCount > chars.Length)
                throw new ArgumentOutOfRangeException("byteIndex + byteCount > chars.Length", byteIndex + byteCount, "Invalid byteIndex and byteCount specified");

            int charCount = GetCharCount(bytes, byteIndex, byteCount);
            if (charIndex + charCount < chars.Length)
                throw new ArgumentOutOfRangeException("charIndex + charCount > chars.Length", charIndex + charCount, "Invalid charIndex and charCount specified");

            const byte zeroMark = 0;
            int charCurIndex = charIndex;
            int charStartIndex = charCurIndex; //индекс "начала" предложения (zeroMark)
            int charEndIndex = -1; //индекс "конца" предложения (zeroMark)
            bool isRightToLeft = false;
            for (int index = byteIndex; index < byteIndex + byteCount; index++)
            {
                if (bytes[index] == zeroMark)
                {
                    charStartIndex = charCurIndex + 1;
                    charEndIndex = -1;
                }
                else if (charCurIndex == charStartIndex) // о направленности судим по первому символу
                {
                    isRightToLeft = bytes[index] > 127; // не строгое условие арабского символа
                    if (isRightToLeft)
                    {
                        //найти "конец" предложения, исключая пробелы
                        int lastIndex = charIndex + charCount;
                        for (int i = index; i < lastIndex && bytes[i] != zeroMark && bytes[i] != '\n'; ++i)
                        {
                            if (bytes[i] != ' ')
                                charEndIndex = i;
                        }
                    }
                }
                int charPos = isRightToLeft && charEndIndex >= charCurIndex && charEndIndex > (charCurIndex - charStartIndex)
                            ? charEndIndex - charCurIndex + charStartIndex
                            : charCurIndex;
                chars[charPos] = ConvertByteToChar(bytes[index]);
                ++charCurIndex;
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
            return new Arabic864Decoder(this);
        }
        public override Encoder GetEncoder()
        {
            return new Arabic864Encoder(this);
        }
        #endregion

        internal class Arabic864Encoder : Encoder
        {
            private readonly Encoding encoding = null;
            internal Arabic864Encoder(Arabic864Encoding encoding)
            {
                this.encoding = encoding;
            }
            public override int GetByteCount(char[] chars, int index, int count, bool flush)
            {
                return this.encoding.GetByteCount(chars, index, count);
            }
            public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush)
            {
                return this.encoding.GetBytes(chars, charIndex, charCount, bytes, byteIndex);
            }
        }
        internal class Arabic864Decoder : Decoder
        {
            private readonly Encoding encoding = null;
            internal Arabic864Decoder(Arabic864Encoding encoding)
            {
                this.encoding = encoding;
            }
            public override int GetCharCount(byte[] chars, int index, int count)
            {
                return this.encoding.GetCharCount(chars, index, count);
            }
            public override int GetChars(byte[] chars, int charIndex, int charCount, char[] bytes, int byteIndex)
            {
                return this.encoding.GetChars(chars, charIndex, charCount, bytes, byteIndex);
            }
        }

        /// <summary>
        /// Таблица соответствия unicode-символа и IBM864 байта 
        /// </summary>
        private static readonly Dictionary<int, byte> tableUni2Ascii = new Dictionary<int, byte> {
            {0x066A, 0x25},
            {0x00B0, 0x80},
            {0x00B7, 0x81},
            {0x2219, 0x82},
            {0x221A, 0x83},
            {0x2592, 0x84},
            {0x2500, 0x85},
            {0x2502, 0x86},
            {0x253C, 0x87},
            {0x2524, 0x88},
            {0x252C, 0x89},
            {0x251C, 0x8A},
            {0x2534, 0x8B},
            {0x2510, 0x8C},
            {0x250C, 0x8D},
            {0x2514, 0x8E},
            {0x2518, 0x8F},
            {0x03B2, 0x90},
            {0x221E, 0x91},
            {0x03C6, 0x92},
            {0x00B1, 0x93},
            {0x00BD, 0x94},
            {0x00BC, 0x95},
            {0x2248, 0x96},
            {0x00AB, 0x97},
            {0x00BB, 0x98},
            {0xFEF7, 0x99},
            {0xFEF8, 0x9A},
            {0xFEFB, 0x9D},
            {0xFEFC, 0x9E},
            {0x00A0, 0xA0},
            {0x00AD, 0xA1},
            {0xFE82, 0xA2},
            {0x00A3, 0xA3},
            {0x00A4, 0xA4},
            {0xFE84, 0xA5},
            {0x20AC, 0xA7},
            {0xFE8E, 0xA8},
            {0xFE8F, 0xA9},
            {0x0628, 0xA9},
            {0xFE95, 0xAA},
            {0x062A, 0xAA},
            {0xFE99, 0xAB},
            {0x062B, 0xAB},
            {0x060C, 0xAC},
            {0xFE9D, 0xAD},
            {0x062C, 0xAD},
            {0xFEA1, 0xAE},
            {0x062D, 0xAE},
            {0xFEA5, 0xAF},
            {0x062E, 0xAF},
            {0x0660, 0xB0},
            {0x0661, 0xB1},
            {0x0662, 0xB2},
            {0x0663, 0xB3},
            {0x0664, 0xB4},
            {0x0665, 0xB5},
            {0x0666, 0xB6},
            {0x0667, 0xB7},
            {0x0668, 0xB8},
            {0x0669, 0xB9},
            {0xFED1, 0xBA},
            {0x0641, 0xBA},
            {0x061B, 0xBB},
            {0xFEB1, 0xBC},
            {0x0633, 0xBC},
            {0xFEB5, 0xBD},
            {0x0634, 0xBD},
            {0xFEB9, 0xBE},
            {0x0635, 0xBE},
            {0x061F, 0xBF},
            {0x00A2, 0xC0},
            {0xFE80, 0xC1},
            {0x0621, 0xC1},
            {0xFE81, 0xC2},
            {0x0622, 0xC2},
            {0xFE83, 0xC3},
            {0x0623, 0xC3},
            {0xFE85, 0xC4},
            {0x0624, 0xC4},
            {0xFECA, 0xC5},
            {0xFE8B, 0xC6},
            {0x0626, 0xC6},
            {0xFE8D, 0xC7},
            {0x0627, 0xC7},
            {0xFE91, 0xC8},
            {0xFE93, 0xC9},
            {0x0629, 0xC9},
            {0xFE97, 0xCA},
            {0xFE9B, 0xCB},
            {0xFE9F, 0xCC},
            {0xFEA3, 0xCD},
            {0xFEA7, 0xCE},
            {0xFEA9, 0xCF},
            {0x062F, 0xCF},
            {0xFEAB, 0xD0},
            {0x0630, 0xD0},
            {0xFEAD, 0xD1},
            {0x0631, 0xD1},
            {0xFEAF, 0xD2},
            {0x0632, 0xD2},
            {0xFEB3, 0xD3},
            {0xFEB7, 0xD4},
            {0xFEBB, 0xD5},
            {0xFEBF, 0xD6},
            {0xFEC1, 0xD7},
            {0x0637, 0xD7},
            {0xFEC5, 0xD8},
            {0x0638, 0xD8},
            {0xFECB, 0xD9},
            {0xFECF, 0xDA},
            {0x00A6, 0xDB},
            {0x00AC, 0xDC},
            {0x00F7, 0xDD},
            {0x00D7, 0xDE},
            {0xFEC9, 0xDF},
            {0x0639, 0xDF},
            {0x0640, 0xE0},
            {0xFED3, 0xE1},
            {0xFED7, 0xE2},
            {0x0642, 0xE2},
            {0xFEDB, 0xE3},
            {0xFEDF, 0xE4},
            {0xFEE3, 0xE5},
            {0xFEE7, 0xE6},
            {0xFEEB, 0xE7},
            {0xFEED, 0xE8},
            {0x0648, 0xE8},
            {0xFEEF, 0xE9},
            {0x0649, 0xE9},
            {0xFEF3, 0xEA},
            {0xFEBD, 0xEB},
            {0x0636, 0xEB},
            {0xFECC, 0xEC},
            {0xFECE, 0xED},
            {0xFECD, 0xEE},
            {0x063A, 0xEE},
            {0xFEE1, 0xEF},
            {0x0645, 0xEF},
            {0xFE7D, 0xF0},
            {0x0651, 0xF1},
            {0xFEE5, 0xF2},
            {0x0646, 0xF2},
            {0xFEE9, 0xF3},
            {0x0647, 0xF3},
            {0xFEEC, 0xF4},
            {0xFEF0, 0xF5},
            {0xFEF2, 0xF6},
            {0xFED0, 0xF7},
            {0xFED5, 0xF8},
            {0xFEF5, 0xF9},
            {0xFEF6, 0xFA},
            {0xFEDD, 0xFB},
            {0x0644, 0xFB},
            {0xFED9, 0xFC},
            {0x0643, 0xFC},
            {0xFEF1, 0xFD},
            {0x064A, 0xFD},
            {0x25A0, 0xFE}
        };

        /// <summary>
        /// Преобразовать unicode-символ в IBM864 байт 
        /// </summary>
        /// <param name="symbol">unicode-символ</param>
        /// <returns>IBM864 байт </returns>
        private static byte ConvertCharToByte(int symbol)
        {
            // Если ASCII подмножество то без изменений 
            if (symbol <= 127)
                return (byte)symbol;
            // invisible markers
            if ((symbol >= 0x202A && symbol <= 0x202E) || symbol == 0x200E || symbol == 0x200F)
                return 0;
            if (tableUni2Ascii.ContainsKey(symbol))
                return tableUni2Ascii[symbol];

            return 0x3F; // ?
        }

        /// <summary>
        /// Таблица соответствия IBM864 байта и unicode-символа
        /// </summary>
        private static readonly Dictionary<byte, int> tableAscii2Uni = new Dictionary<byte, int> {
            {0x80, 0x00B0},
            {0x81, 0x00B7},
            {0x82, 0x2219},
            {0x83, 0x221A},
            {0x84, 0x2592},
            {0x85, 0x2500},
            {0x86, 0x2502},
            {0x87, 0x253C},
            {0x88, 0x2524},
            {0x89, 0x252C},
            {0x8A, 0x251C},
            {0x8B, 0x2534},
            {0x8C, 0x2510},
            {0x8D, 0x250C},
            {0x8E, 0x2514},
            {0x8F, 0x2518},
            {0x90, 0x03B2},
            {0x91, 0x221E},
            {0x92, 0x03C6},
            {0x93, 0x00B1},
            {0x94, 0x00BD},
            {0x95, 0x00BC},
            {0x96, 0x2248},
            {0x97, 0x00AB},
            {0x98, 0x00BB},
            {0x99, 0xFEF7},
            {0x9A, 0xFEF8},
            {0x9D, 0xFEFB},
            {0x9E, 0xFEFC},
            {0xA0, 0x00A0},
            {0xA1, 0x00AD},
            {0xA2, 0xFE82},
            {0xA3, 0x00A3},
            {0xA4, 0x00A4},
            {0xA5, 0xFE84},
            {0xA7, 0x20AC},
            {0xA8, 0xFE8E},
            {0xA9, 0xFE8F},
            {0xAA, 0xFE95},
            {0xAB, 0xFE99},
            {0xAC, 0x060C},
            {0xAD, 0xFE9D},
            {0xAE, 0xFEA1},
            {0xAF, 0xFEA5},
            {0xB0, 0x0660},
            {0xB1, 0x0661},
            {0xB2, 0x0662},
            {0xB3, 0x0663},
            {0xB4, 0x0664},
            {0xB5, 0x0665},
            {0xB6, 0x0666},
            {0xB7, 0x0667},
            {0xB8, 0x0668},
            {0xB9, 0x0669},
            {0xBA, 0xFED1},
            {0xBB, 0x061B},
            {0xBC, 0xFEB1},
            {0xBD, 0xFEB5},
            {0xBE, 0xFEB9},
            {0xBF, 0x061F},
            {0xC0, 0x00A2},
            {0xC1, 0xFE80},
            {0xC2, 0xFE81},
            {0xC3, 0xFE83},
            {0xC4, 0xFE85},
            {0xC5, 0xFECA},
            {0xC6, 0xFE8B},
            {0xC7, 0xFE8D},
            {0xC8, 0xFE91},
            {0xC9, 0xFE93},
            {0xCA, 0xFE97},
            {0xCB, 0xFE9B},
            {0xCC, 0xFE9F},
            {0xCD, 0xFEA3},
            {0xCE, 0xFEA7},
            {0xCF, 0xFEA9},
            {0xD0, 0xFEAB},
            {0xD1, 0xFEAD},
            {0xD2, 0xFEAF},
            {0xD3, 0xFEB3},
            {0xD4, 0xFEB7},
            {0xD5, 0xFEBB},
            {0xD6, 0xFEBF},
            {0xD7, 0xFEC1},
            {0xD8, 0xFEC5},
            {0xD9, 0xFECB},
            {0xDA, 0xFECF},
            {0xDB, 0x00A6},
            {0xDC, 0x00AC},
            {0xDD, 0x00F7},
            {0xDE, 0x00D7},
            {0xDF, 0xFEC9},
            {0xE0, 0x0640},
            {0xE1, 0xFED3},
            {0xE2, 0xFED7},
            {0xE3, 0xFEDB},
            {0xE4, 0xFEDF},
            {0xE5, 0xFEE3},
            {0xE6, 0xFEE7},
            {0xE7, 0xFEEB},
            {0xE8, 0xFEED},
            {0xE9, 0xFEEF},
            {0xEA, 0xFEF3},
            {0xEB, 0xFEBD},
            {0xEC, 0xFECC},
            {0xED, 0xFECE},
            {0xEE, 0xFECD},
            {0xEF, 0xFEE1},
            {0xF0, 0xFE7D},
            {0xF1, 0x0651},
            {0xF2, 0xFEE5},
            {0xF3, 0xFEE9},
            {0xF4, 0xFEEC},
            {0xF5, 0xFEF0},
            {0xF6, 0xFEF2},
            {0xF7, 0xFED0},
            {0xF8, 0xFED5},
            {0xF9, 0xFEF5},
            {0xFA, 0xFEF6},
            {0xFB, 0xFEDD},
            {0xFC, 0xFED9},
            {0xFD, 0xFEF1},
            {0xFE, 0x25A0}
        };

        /// <summary>
        /// Преобразовать IBM864 байт в unicode-символ 
        /// </summary>
        /// <param name="symbol">IBM864 байт</param>
        /// <returns>unicode-символ</returns>
        private static char ConvertByteToChar(byte symbol)
        {
            int result = 0x3F; // ?

            // Если ASCII подмножество то без изменений 
            if (symbol <= 127)
                result = (char) symbol;
            else if (symbol == 0)
                result = 0x200E;
            else if (tableAscii2Uni.ContainsKey(symbol))
                result = tableAscii2Uni[symbol];

            return (char)result;
        }
    }
}
