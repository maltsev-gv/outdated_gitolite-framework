using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization
{
    internal interface IPersistedEntityFactory
    {
        [NotNull]
        PersistedEntity Create();
    }
}