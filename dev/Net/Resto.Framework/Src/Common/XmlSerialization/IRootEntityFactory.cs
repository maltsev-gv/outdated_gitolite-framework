using JetBrains.Annotations;
using Resto.Framework.Data;

namespace Resto.Framework.Common.XmlSerialization
{
    internal interface IRootEntityFactory<TRootEntityBaseType> where TRootEntityBaseType : Entity, IRootEntity
    {
        [NotNull]
        TRootEntityBaseType Create();
    }
}