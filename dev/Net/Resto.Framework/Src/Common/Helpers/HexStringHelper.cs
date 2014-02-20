using System;
using System.Text;

using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class HexStringHelper
    {
        /// <summary>
        /// Преобразование бинарных данных в hex-строку
        /// </summary>
        [NotNull]
        public static string ToHexString([NotNull] this byte[] data)
        {
            if (data == null)
                throw new ArgumentNullException("data");

            return data.ToHexString(0, data.Length);
        }

        [NotNull]
        public static string ToHexString([NotNull] this byte[] data, int offset, int count)
        {
            return BitConverter.ToString(data, offset, count).Replace("-", string.Empty);
        }
    }
}