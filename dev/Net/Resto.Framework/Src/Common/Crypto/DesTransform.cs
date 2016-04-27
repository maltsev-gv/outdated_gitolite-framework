using System.IO;
using System.Security.Cryptography;

namespace Resto.Framework.Common.Crypto
{
    /// <summary>
    /// Класс, предоставляющий кодировщик (encoder) и декодировщик (decoder),
    /// работающих по алгоритму DES с заданными ключом и вектором.
    /// </summary>
    public class DesTransform
    {
        #region Fields

        /// <summary>
        /// Ключ
        /// </summary>
        private readonly byte[] rgbKey;

        /// <summary>
        /// Вектор инициализации
        /// </summary>
        private readonly byte[] rgbIV;

        /// <summary>
        /// Поле для свойства <see cref="Encryptor"/>
        /// </summary>
        private ICryptoTransform encryptor;

        /// <summary>
        /// Поле для свойства <see cref="Decryptor"/>
        /// </summary>
        private ICryptoTransform decryptor;

        #endregion

        #region Constructor

        public DesTransform(byte[] rgbKey, byte[] rgbIV)
        {
            this.rgbKey = rgbKey;
            this.rgbIV = rgbIV;
        }

        #endregion

        #region Public

        /// <summary>
        /// Кодировщик
        /// </summary>
        public ICryptoTransform Encryptor
        {
            get
            {
                if (encryptor == null)
                {
                    using (var desCryptoServiceProvider = new DESCryptoServiceProvider())
                    {
                        encryptor = desCryptoServiceProvider.CreateEncryptor(rgbKey, rgbIV);
                    }
                }

                return encryptor;
            }
        }

        /// <summary>
        /// Декодировщик
        /// </summary>
        public ICryptoTransform Decryptor
        {
            get
            {
                if (decryptor == null)
                {
                    using (var desCryptoServiceProvider = new DESCryptoServiceProvider())
                    {
                        decryptor = desCryptoServiceProvider.CreateDecryptor(rgbKey, rgbIV);
                    }
                }

                return decryptor;
            }
        }

        /// <summary>
        /// Возвращает поток, шифрующий или дешифрующий данный
        /// поток <paramref name="baseStream"/>.
        /// </summary>
        /// <param name="mode">Режим (шифрование или дешифрование)</param>
        /// <param name="baseStream">Поток который нужно шифровать или дешифровать</param>
        public CryptoStream GetCryptoStream(CryptoStreamMode mode, Stream baseStream)
        {
            var transform = mode == CryptoStreamMode.Write ? Encryptor : Decryptor;
            return new CryptoStream(baseStream, transform, mode);
        }

        #endregion
    }
}