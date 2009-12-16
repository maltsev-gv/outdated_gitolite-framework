using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using Resto.Framework.Common.ObjectPaths;
using JetBrains.Annotations;
using Wintellect.PowerCollections;

namespace Resto.Framework.Common.DependencyTracking
{
    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        private sealed class PropertiesDependenciesMapping
        {
            #region Fields
            private readonly HashSet<DependencyPropertyKey> dependentProperties = new HashSet<DependencyPropertyKey>();

            private readonly MultiDictionary<ObjectPath.Path, DependencyPropertyKey> pathToDependentProperties =
                new MultiDictionary<ObjectPath.Path, DependencyPropertyKey>(false);

            private readonly HashSet<ObjectPath.Path> paths = new HashSet<ObjectPath.Path>();
            #endregion

            #region Methods
            internal bool ContainsProperty(DependencyPropertyKey dependentProperty)
            {
                return dependentProperties.Contains(dependentProperty);
            }

            internal void Add([NotNull] DependencyPropertyKey dependentProperty,
                              [NotNull] ObjectPath.Path path)
            {
                Debug.Assert(!dependentProperties.Contains(dependentProperty));

                dependentProperties.Add(dependentProperty);
                
                pathToDependentProperties.Add(path, dependentProperty);
                paths.Add(path);
            }
            #endregion

            #region Props
            internal IEnumerable<DependencyPropertyKey> this[[NotNull] ObjectPath.Path path]
            {
                get { return pathToDependentProperties[path]; }
            }

            internal IEnumerable<DependencyPropertyKey> DependentProperties
            {
                get { return dependentProperties; }
            }

            internal IEnumerable<ObjectPath.Path> Paths
            {
                get { return paths; }
            }
            #endregion
        }
    }
}
