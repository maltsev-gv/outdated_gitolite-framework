using System;
using JetBrains.Annotations;

namespace Resto.Framework.Common.XmlSerialization.Serializers
{
    internal sealed class StringSerializer : BaseNullableAtomSerializer<string>
    {
        [NotNull]
        [Pure]
        protected override string ToString([NotNull] string value, bool _)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            return value;
        }

        [NotNull]
        [Pure]
        protected override string DeserializeFromString([NotNull] string text)
        {
            if (text == null)
                throw new ArgumentNullException("text");

            return text;
        }
    }
}