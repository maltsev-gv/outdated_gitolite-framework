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

        public static Expression CloneAndReplaceParam(this Expression expr,
            ParameterExpression paramWhat, Expression paramWith)
        {
            // Добавить типы выражений, если возникнет потребность (Call, Invoke, ArrayIndex...)
            switch (expr.NodeType)
            {
                case ExpressionType.MemberAccess:
                    return Expression.PropertyOrField(
                        ((MemberExpression)expr).Expression.CloneAndReplaceParam(paramWhat, paramWith),
                        ((MemberExpression)expr).Member.Name);
                case ExpressionType.Parameter:
                    return expr == paramWhat ? paramWith : expr;
                case ExpressionType.Not:
                    return Expression.Not(
                        ((UnaryExpression)expr).Operand.CloneAndReplaceParam(paramWhat, paramWith));
                default:
                    throw new NotSupportedException(
                        string.Format("Expression type {0} is not supported. Add support if necessary.", expr.NodeType));
            }
        }
    }
}
