using System;
using System.Windows.Markup;
using System.Xaml;
using System.Xaml.Schema;
using Resto.Framework.Common;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public sealed class GenericTypeExtension : TypeExtension
    {
        private const string GenericTypeNameFormat = "{0}\x60{1}"; // например, Tuple`1 для Tuple<T>
        private readonly string namespacePrefix, typeName;
        private readonly Type[] typeArguments;

        public GenericTypeExtension(string typeFullName, Type typeArgument1)
            : this(typeFullName, new[] { typeArgument1 })
        { }

        public GenericTypeExtension(string typeFullName, Type typeArgument1, Type typeArgument2)
            : this(typeFullName, new[] { typeArgument1, typeArgument2 })
        { }

        public GenericTypeExtension(string typeFullName, Type typeArgument1, Type typeArgument2, Type typeArgument3)
            : this(typeFullName, new[] { typeArgument1, typeArgument2, typeArgument3 })
        { }

        public GenericTypeExtension(string typeFullName, Type typeArgument1, Type typeArgument2, Type typeArgument3, Type typeArgument4)
            : this(typeFullName, new[] { typeArgument1, typeArgument2, typeArgument3, typeArgument4 })
        { }

        private GenericTypeExtension(string typeFullName, Type[] typeArguments)
        {
            this.typeArguments = typeArguments;

            var typeFullNameParts = typeFullName.Split(new[] { ':' }, 2); // например, System:Tuple
            namespacePrefix = typeFullNameParts[0];
            typeName = string.Format(GenericTypeNameFormat, typeFullNameParts[1], typeArguments.Length);
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            var namespaceResolver = serviceProvider.GetService<IXamlNamespaceResolver>();
            var schemaContextProvider = serviceProvider.GetService<IXamlSchemaContextProvider>();

            var namespaceName = namespaceResolver.GetNamespace(namespacePrefix);
            var type = schemaContextProvider.SchemaContext.GetXamlType(new XamlTypeName(namespaceName, typeName));

            return type.UnderlyingType.MakeGenericType(typeArguments);
        }
    }
}