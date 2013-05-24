using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Data;

using DynamicExpression = System.Linq.Dynamic.DynamicExpression;
using Expression = System.Linq.Expressions.Expression;

namespace Resto.Framework.WpfCommon.Converters
{
    public sealed class LambdaConverter : IValueConverter
    {
        private const char ExpressionsSeparator = ';';
        private static readonly Dictionary<Key, Delegate> Converters = new Dictionary<Key, Delegate>();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (parameter is Delegate)
            {
                return ((Delegate)parameter).DynamicInvoke(value);
            }
            if (parameter is LambdaExpression)
            {
                var dlg = ((LambdaExpression)parameter).Compile();
                return dlg.DynamicInvoke(value);
            }

            var exprStrings = parameter.ToString().Split(ExpressionsSeparator);
            return Invoke(exprStrings[0], value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var exprStrings = parameter.ToString().Split(ExpressionsSeparator);
            if (exprStrings.Length < 2)
                throw new NotSupportedException();

            return Invoke(exprStrings[1], value);
        }

        private static object Invoke(string exprString, object value)
        {
            if (Equals(value, DependencyProperty.UnsetValue))
                return DependencyProperty.UnsetValue;

            var key = GetKey(exprString, value);
            if (Converters.ContainsKey(key))
                return Converters[key].DynamicInvoke(value);

            var expr = DynamicExpression.ParseLambda(GetType(value), typeof(object), exprString);
            var dlg = expr.Compile();
            Converters[key] = dlg;
            return dlg.DynamicInvoke(value);
        }

        public static object Invoke(string exprString, object[] values)
        {
            if (values.Contains(DependencyProperty.UnsetValue))
                return DependencyProperty.UnsetValue;

            var key = GetKey(exprString, values);
            if (Converters.ContainsKey(key))
                return Converters[key].DynamicInvoke(values);

            var parameters = values.Select((v, i) => Expression.Parameter(GetType(v), GetName(i))).ToArray();
            var expr = DynamicExpression.ParseLambda(parameters, typeof(object), exprString);

            var dlg = expr.Compile();
            Converters[key] = dlg;
            return dlg.DynamicInvoke(values);
        }

        private static Type GetType(object o)
        {
            return o == null ? typeof(object) : o.GetType();
        }

        private static string GetName(int i)
        {
            return "x" + i;
        }

        private static Key GetKey(string exprString, params object[] values)
        {
            //return string.Format("{0}@{1}", exprString, string.Join("@", values.Select(o => o == null ? "System.Object" : o.GetType().FullName).ToArray()));
            return new Key(exprString, values.Select(v => GetType(v)).ToArray());
        }

        private struct Key
        {
            private readonly string expression;
            private readonly Type[] parameterTypes;

            public Key(string expression, Type[] parameterTypes)
            {
                this.expression = expression;
                this.parameterTypes = parameterTypes;
            }

            public override bool Equals(object obj)
            {
                if (!(obj is Key))
                    return false;
                return Equals((Key)obj);
            }

            private bool Equals(Key other)
            {
                return Equals(other.expression, expression) && EqualParameters(other.parameterTypes, parameterTypes);
            }

            private static bool EqualParameters(Type[] otherParameterTypes, Type[] types)
            {
                if (ReferenceEquals(otherParameterTypes, types))
                    return true;
                if (otherParameterTypes.Length != types.Length)
                    return false;

                return !otherParameterTypes.Where((t, i) => types[i] != t).Any();
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    return ((expression != null ? expression.GetHashCode() : 0) * 397) ^ (parameterTypes != null ? GetParameterTypesHashCode() : 0);
                }
            }

            private int GetParameterTypesHashCode()
            {
                var hashCode = 0;
                foreach (var type in parameterTypes)
                {
                    hashCode ^= type.GetHashCode();
                    hashCode *= 397;
                }
                return hashCode;
            }
        }
    }
}