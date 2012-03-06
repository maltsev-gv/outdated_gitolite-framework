using System;
using JetBrains.Annotations;

namespace Resto.Framework.Common.Barcodes
{
    /// <summary>
    /// Произвольный штрихкод, представленный в виде строки.
    /// </summary>
    public sealed class ArbitraryBarcode : IBarcode
    {
        [NotNull]
        private readonly string value;

        public ArbitraryBarcode([NotNull] string value)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            this.value = value;
        }

        public string BarcodeString
        {
            get { return value; }
        }

        [NotNull]
        public string Value
        {
            get { return value; }
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
