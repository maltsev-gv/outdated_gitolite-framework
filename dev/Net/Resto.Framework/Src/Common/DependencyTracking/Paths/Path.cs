using System;
using System.Collections.Specialized;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking.Paths
{
    public static partial class Path
    {
        public static BasePath Create<T>([NotNull] Func<T, INotifyCollectionChanged> collectionAccessor)
        {
            return new DependencyObjectToINotifyCollectionChangedPath<T>(collectionAccessor);
        }

        public static BasePath Create([NotNull] DependencyProperty dependencyProperty)
        {
            return new DependencyObjectToDependencyPropertyPath(dependencyProperty);
        }

        public static BasePath Create<T>([NotNull] Func<T, object> objectAccessor)
        {
            return new DependencyObjectToDependencyObjectPath<T>(objectAccessor);
        }
    }
}
