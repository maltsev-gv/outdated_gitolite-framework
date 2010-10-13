using System;
using System.Collections.Generic;
using System.Windows.Markup;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public class GenericTypeExtension : TypeExtension
    {
        private readonly List<Type> typeArguments = new List<Type>();

        public List<Type> TypeArguments
        {
            get { return typeArguments; }
        }

        public GenericTypeExtension() { }

        public GenericTypeExtension(string typeName)
        {
            TypeName = typeName;
        }

        public GenericTypeExtension(string typeName, Type typeArgument1)
        {
            TypeName = typeName;
            TypeArguments.Add(typeArgument1);
        }

        public GenericTypeExtension(string typeName, Type typeArgument1, Type typeArgument2)
        {
            TypeName = typeName;
            TypeArguments.Add(typeArgument1);
            TypeArguments.Add(typeArgument2);
        }

        public GenericTypeExtension(string typeName, Type typeArgument1, Type typeArgument2, Type typeArgument3)
        {
            TypeName = typeName;
            TypeArguments.Add(typeArgument1);
            TypeArguments.Add(typeArgument2);
            TypeArguments.Add(typeArgument3);
        }

        public GenericTypeExtension(string typeName, Type typeArgument1, Type typeArgument2, Type typeArgument3, Type typeArgument4)
        {
            TypeName = typeName;
            TypeArguments.Add(typeArgument1);
            TypeArguments.Add(typeArgument2);
            TypeArguments.Add(typeArgument3);
            TypeArguments.Add(typeArgument4);
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var xamlTypeResolver = serviceProvider.GetService(typeof(IXamlTypeResolver)) as IXamlTypeResolver;
            if (xamlTypeResolver == null)
            {
                throw new Exception("IXamlTypeResolver required");
            }

            Type type = xamlTypeResolver.Resolve(string.Format("{0}`{1}", TypeName, TypeArguments.Count));
            if (type == null)
            {
                throw new Exception("Generic type is not resolved");
            }

            return type.MakeGenericType(TypeArguments.ToArray());
        }
    }
}