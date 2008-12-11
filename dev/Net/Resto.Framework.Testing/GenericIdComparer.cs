using System;
using System.Collections;
using System.Linq;
using System.Reflection;

namespace Resto.Framework.Testing
{
    public class GenericIdComparer<X, Y> : IComparer
    {
        private readonly PropertyInfo IdPropX;
        private readonly PropertyInfo IdPropY;

        public GenericIdComparer()
        {
            IdPropX = GetIdProperty(typeof(X));
            IdPropY = GetIdProperty(typeof(Y));
        }

        private static PropertyInfo GetIdProperty(Type type)
        {
            PropertyInfo prop = type.GetProperty("Id", typeof(Guid));
            return prop ?? type.GetInterfaces().Select(i => i.GetProperty("Id", typeof(Guid))).First(i => i != null);
        }

        public int Compare(object x, object y)
        {
            return ((Guid)IdPropX.GetValue(x, null)).CompareTo((Guid)IdPropY.GetValue(y, null));
        }
    }
}
