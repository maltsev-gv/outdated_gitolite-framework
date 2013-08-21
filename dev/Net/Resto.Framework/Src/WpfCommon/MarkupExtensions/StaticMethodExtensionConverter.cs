using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Security;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public class StaticMethodExtensionConverter : TypeConverter
    {
        // Methods
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            return ((destinationType == typeof(InstanceDescriptor)) || base.CanConvertTo(context, destinationType));
        }

        [SecuritySafeCritical, SecurityCritical]
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType != typeof (InstanceDescriptor))
                return base.ConvertTo(context, culture, value, destinationType);
            
            var extension = value as StaticMethodExtension;
            if (extension == null)
                throw new ArgumentException("value must be of type StaticExtension");
            
            return new InstanceDescriptor(typeof(StaticMethodExtension).GetConstructor(new[] { typeof(string) }), new object[] { extension.Member });
        }
    }
}