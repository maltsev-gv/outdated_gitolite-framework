using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Windows.Markup;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    [TypeConverter(typeof(StaticMethodExtensionConverter)), MarkupExtensionReturnType(typeof(Delegate))]
    public class StaticMethodExtension : MarkupExtension
    {
        private const string BadStaticExceptionFormat = "'{0}' StaticMethodExtension value cannot be resolved to static method only.";
        private const string NoContextExceptionFormat = "Markup extension 'StaticMethodExtension' requires 'IXamlTypeResolver' be implemented in the IServiceProvider for ProvideValue.";

        [ConstructorArgument("member")]
        public string Member { get; set; }

        public StaticMethodExtension()
        {
        }

        public StaticMethodExtension(string member)
        {
            if (member == null)
            {
                throw new ArgumentNullException("member");
            }
            Member = member;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            if (Member == null)
                throw new InvalidOperationException("Member must not be null");

            var index = Member.IndexOf('.');
            if (index < 0)
                throw new ArgumentException(string.Format(BadStaticExceptionFormat, Member));

            var qualifiedTypeName = Member.Substring(0, index);
            if (qualifiedTypeName == string.Empty)
                throw new ArgumentException(string.Format(BadStaticExceptionFormat, Member));

            var service = serviceProvider.GetService(typeof(IXamlTypeResolver)) as IXamlTypeResolver;
            if (service == null)
                throw new ArgumentException(NoContextExceptionFormat);

            var memberType = service.Resolve(qualifiedTypeName);
            var memberName = Member.Substring(index + 1, (Member.Length - index) - 1);
            if (memberName == string.Empty)
                throw new ArgumentException(string.Format(BadStaticExceptionFormat, Member));

            return GetDelegate(memberName, memberType);
        }

        private static object GetDelegate(string memberName, Type memberType)
        {
            var methodInfo = memberType.GetMethod(memberName, BindingFlags.FlattenHierarchy | BindingFlags.Public | BindingFlags.Static);
            return methodInfo.ReturnType == typeof(void) ? GetAction(methodInfo) : GetFunc(methodInfo); 
        }

        private static Delegate GetAction(MethodInfo methodInfo)
        {
            var parameterTypes = methodInfo.GetParameters().Select(pi => pi.ParameterType).ToArray();
            return Delegate.CreateDelegate(Expression.GetActionType(parameterTypes), methodInfo);
        }

        private static Delegate GetFunc(MethodInfo methodInfo)
        {
            return Delegate.CreateDelegate(Expression.GetFuncType(GetFuncTypeArguments(methodInfo).ToArray()), methodInfo);    
        }

        private static IEnumerable<Type> GetFuncTypeArguments(MethodInfo info)
        {
            foreach (var parameter in info.GetParameters())
                yield return parameter.ParameterType;
            yield return info.ReturnType;
        }
    }
}