using System;
using System.Diagnostics;
using System.Linq.Expressions;
using JetBrains.Annotations;

namespace Resto.Framework.Xml
{
    [Obsolete]
    public sealed class EnumClassConverter : AtomConverter
    {
        private readonly Func<string, object> parse;
        private readonly Func<object, string> getValue;

        public EnumClassConverter([NotNull] Type enumClassType)
        {
            if (enumClassType == null)
                throw new ArgumentNullException("enumClassType");

            parse = CreateParseDelegate(enumClassType);
            getValue = CreateGetValueDelegate(enumClassType);
        }

        private static Func<string, object> CreateParseDelegate([NotNull] Type enumClassType)
        {
            Debug.Assert(enumClassType != null);

            var methodParse = enumClassType.GetMethod("Parse", new[] { typeof(string) });
            if (methodParse == null)
                throw new ConverterException("Cannot find method Parse(string) in " + enumClassType);
            if (!methodParse.IsStatic)
                throw new ConverterException("Cannot find static method Parse(string) in " + enumClassType);


            var param = Expression.Parameter(typeof(string), "value");
            var parseCall = Expression.Call(methodParse, param);

            var lambda = Expression.Lambda(typeof(Func<string, object>), parseCall, param);
            var compiled = (Func<string, object>)lambda.Compile();
            return compiled;
        }

        private static Func<object, string> CreateGetValueDelegate([NotNull] Type enumClassType)
        {
            Debug.Assert(enumClassType != null);

            var propertyValue = enumClassType.GetProperty("_Value", typeof(string));
            if (propertyValue == null)
                throw new ConverterException("Cannot find property _Value in " + enumClassType);

            var param = Expression.Parameter(typeof(object), "obj");
            var cast = Expression.ConvertChecked(param, enumClassType);
            var prop = Expression.Property(cast, propertyValue);

            var lambda = Expression.Lambda(typeof(Func<object, string>), prop, param);
            var compiled = (Func<object, string>)lambda.Compile();
            return compiled;
        }

        protected override string Format(object value)
        {
            return getValue(value);
        }

        protected override object Parse(string text)
        {
            return parse(text);
        }
    }
}