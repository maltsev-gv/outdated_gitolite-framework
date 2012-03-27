using System;

namespace Resto.Framework.Xml
{
    public interface IWriteContext
    {
        bool IsChildEntityRegistered(Guid entityId);
        void RegisterChildEntity(Guid entityId);
        IWriteContext CreateNew();
    }
}