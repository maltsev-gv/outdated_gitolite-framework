using System;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public static class GuidExtention
    {
        [Pure]
        public static bool IsEmpty(this Guid guid)
        {
            return guid == Guid.Empty;
        }
    }
}
