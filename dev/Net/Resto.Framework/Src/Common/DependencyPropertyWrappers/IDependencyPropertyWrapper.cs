using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyPropertyWrappers
{
    public interface IDependencyPropertyWrapper
    {
        void AddValueChanged([NotNull] DependencyObject dependencyObject, [NotNull] PropertyChangedCallback propertyChangedCallback);
        void RemoveValueChanged([NotNull] DependencyObject dependencyObject, [NotNull] PropertyChangedCallback propertyChangedCallback);
    }
}
