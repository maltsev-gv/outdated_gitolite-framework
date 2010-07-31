using System;
using System.Text.RegularExpressions;

namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Линейный штрихкод
    /// </summary>
    public class BarCode
    {
        public readonly string Data;

        public BarCode(string data)
        {
            if (data == null)
                throw new ArgumentNullException("data");
            if (string.IsNullOrEmpty(data))
                throw new ArgumentException("data");
            
            Data = data;
        }

        public override string ToString()
        {
            return Data;
        }
    }
}
