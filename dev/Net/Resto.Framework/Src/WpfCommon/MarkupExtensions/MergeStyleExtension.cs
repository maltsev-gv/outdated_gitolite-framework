using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Markup;
using Resto.Framework.Common;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    /// <summary>
    /// Расширение, позволяющее наследовать стили сразу от нескольких базовых стилей
    /// Использование: <style BasedOn="{MarkupExtensions:MergeStyle style1, style2, ...}"></style>
    /// Из-за бага в WPF 3.5, можно использовать только в WPF 4.0
    /// </summary>
    [MarkupExtensionReturnType(typeof(Style))]
    public sealed class MergeStyleExtension : MarkupExtension
    {
        private object[] ResourceKeys { get; set; }

        public MergeStyleExtension(string inputResourceKeys)
        {
            if (inputResourceKeys == null)
                throw new ArgumentNullException("inputResourceKeys");

            ResourceKeys = inputResourceKeys.Split(new[] {' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

            if (ResourceKeys.Length == 0)
                throw new ArgumentException("No input resource keys specified.");
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            IProvideValueTarget provideValueTarget = null;
            if (serviceProvider != null)
                provideValueTarget = serviceProvider.GetService(typeof(IProvideValueTarget)) as IProvideValueTarget;

            if (provideValueTarget == null)
                throw new InvalidOperationException(string.Format("MergeStyleExtension requires 'IProvideValueTarget' be implemented in the IServiceProvider for ProvideValue."));

            var style = provideValueTarget.TargetObject as Style;
            if (style == null)
                throw new InvalidOperationException("MergeStyleExtension can be used only with styles");

            var propertyInfo = provideValueTarget.TargetProperty as PropertyInfo;
            var requiredPropertyName = "BasedOn";
            if (propertyInfo == null || propertyInfo.Name != requiredPropertyName)
                throw new InvalidOperationException(string.Format("MergeStyleExtension can be used only for '{0}' property", requiredPropertyName));

            return GetMergedStyle(serviceProvider);
        }

        private object GetMergedStyle(IServiceProvider serviceProvider)
        {
            var baseStyles = GetBaseStyles(serviceProvider);
            var requiredTargetType = GetRequiredMergedTargetType(baseStyles);
            var mergedBaseStyle = new Style(requiredTargetType);

            mergedBaseStyle.Setters.AddRange(baseStyles.SelectMany(s => s.Setters).OfType<Setter>()
                .GroupBy(s => s.Property).Select(s => s.Last()).Cast<SetterBase>());
            mergedBaseStyle.Setters.AddRange(baseStyles.SelectMany(s => s.Setters).OfType<EventSetter>()
                .Select(es => new EventSetter(es.Event, es.Handler) { HandledEventsToo = es.HandledEventsToo }).Cast<SetterBase>());
            mergedBaseStyle.Triggers.AddRange(baseStyles.SelectMany(s => s.Triggers));
            foreach (var baseStyle in baseStyles)
            {
                foreach (var key in baseStyle.Resources.Keys)
                {
                    mergedBaseStyle.Resources[key] = baseStyle.Resources[key];
                }
            }
            return mergedBaseStyle;
        }

        private static Type GetRequiredMergedTargetType(IEnumerable<Style> baseStyles)
        {
            return baseStyles
                .Where(s => s.TargetType != null)
                .Select(s => s.TargetType)
                .Aggregate((type, nextType) =>
                {
                    if (nextType.IsAssignableFrom(type))
                        return type;
                    if (type.IsAssignableFrom(nextType))
                        return nextType;
                    throw new InvalidOperationException(string.Format("Type '{0}' is incompatable with target types of previous styles", nextType.Name));
                }) ?? typeof(IFrameworkInputElement);
        }

        private List<Style> GetBaseStyles(IServiceProvider serviceProvider)
        {
            return ResourceKeys
                .Select(r => new StaticResourceExtension(r).ProvideValue(serviceProvider))
                .Cast<Style>().ToList();
        }
    }
}
