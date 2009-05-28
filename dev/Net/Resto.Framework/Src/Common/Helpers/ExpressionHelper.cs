using System;
using System.Linq.Expressions;

namespace Resto.Framework.Common
{
    public static class ExpressionHelper
    {
        public static string GetPropertyName<T, U>(Expression<Func<T, U>> expr)
        {
            return ((MemberExpression)expr.Body).Member.Name;
        }
    }
}
