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
            if (data == null)
                throw new ArgumentNullException("data");
            if (offset < 0 || offset >= data.Length)
                throw new ArgumentOutOfRangeException("offset", offset, "offset must be nonnegative and less tha data.Length");
            if (count < 0)
                throw new ArgumentOutOfRangeException("count", count, "count must be nonnegative");
            if (offset + count > data.Length)
                throw new ArgumentException("offset + count out of range");

            var s = new StringBuilder(count * 2);
            for (var i = offset; i <= offset + count - 1; i++)
                s.Append(data[i].ToString("X02"));

            return s.ToString();
        }
    }
}