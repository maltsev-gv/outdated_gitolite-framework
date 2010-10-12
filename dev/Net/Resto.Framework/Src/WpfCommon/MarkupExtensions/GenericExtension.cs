using System;
using System.Collections.Generic;
using System.Windows.Markup;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public class GenericExtension : MarkupExtension
    {
        private readonly List<Type> typeArguments = new List<Type>();
        public List<Type> TypeArguments
        {
            get { return typeArguments; }

        }

        public string TypeName { get; set; }

        public GenericExtension() { }

        public GenericExtension(string typeName)
        {
            TypeName = typeName;
        }

        public GenericExtension(string typeName, Type typeArgument1)
        {
            TypeName = typeName;
            TypeArguments[0] = typeArgument1;
        }

        public GenericExtension(string typeName, Type typeArgument1, Type typeArgument2)
        {
            TypeName = typeName;
            TypeArguments[0] = typeArgument1;
            TypeArguments[1] = typeArgument2;
        }

        public GenericExtension(string typeName, Type typeArgument1, Type typeArgument2, Type typeArgument3)
        {
            TypeName = typeName;
            TypeArguments[0] = typeArgument1;
            TypeArguments[1] = typeArgument2;
            TypeArguments[2] = typeArgument3;
        }

        public GenericExtension(string typeName, Type typeArgument1, Type typeArgument2, Type typeArgument3, Type typeArgument4)
        {
            TypeName = typeName;
            TypeArguments[0] = typeArgument1;
            TypeArguments[1] = typeArgument2;
            TypeArguments[2] = typeArgument3;
            TypeArguments[3] = typeArgument4;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var xamlTypeResolver = serviceProvider.GetService(typeof(IXamlTypeResolver)) as IXamlTypeResolver;
            if (xamlTypeResolver == null)
            {
                throw new Exception("IXamlTypeResolver required");
            }

            var type = xamlTypeResolver.Resolve(string.Format("{0}`{1}", TypeName, TypeArguments.Count));
            if (type == null)
            {
                throw new Exception("Generic type is not resolved");
            }

            var genericType = type.MakeGenericType(TypeArguments.ToArray());
            return Activator.CreateInstance(genericType);
        }
    }
}