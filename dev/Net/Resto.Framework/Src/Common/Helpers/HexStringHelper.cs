using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resto.Framework.Common
{
    public static class HexStringHelper
    {
        /// <summary>
        /// Преобразование бинарных данных в hex-строку
        /// </summary>
        public static string ToHexString(this byte[] data)
        {
            var s = new StringBuilder(data.Length*2);
            foreach (byte b in data)
                s.Append(b.ToString("X02"));
            return s.ToString();
        }
    }
}
