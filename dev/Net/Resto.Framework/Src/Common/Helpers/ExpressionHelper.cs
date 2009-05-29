using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Resto.Framework.Common
{
    public static class ExpressionHelper
    {
        public static string GetPropertyName<T, U>(Expression<Func<T, U>> expr)
        {
            return ((MemberExpression)expr.Body).Member.Name;
        }

        public static void GetObjectAndPropertyName<TObj, TProp>(Expression<Func<TProp>> lambda, out TObj obj, out string propName)
            where TObj : class
        {
            propName = ((MemberExpression)lambda.Body).Member.Name;
            object param = ((ConstantExpression)((MemberExpression)((MemberExpression)lambda.Body).Expression).Expression).Value;
            FieldInfo paramProp = param.GetType().GetFields().Single();
            obj = (TObj)paramProp.GetValue(param);
        }
    }
}
