using System;
using System.Collections.Generic;
using System.Windows;
using Resto.Framework.Common.DependencyTracking.Paths;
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

            private readonly MultiDictionary<Path.BasePath, DependencyPropertyKey> pathToDependentProperties =
                new MultiDictionary<Path.BasePath, DependencyPropertyKey>(false);

            private readonly List<Path.BasePath> pathsList = new List<Path.BasePath>();
            #endregion

            #region Methods
            internal bool Contains(DependencyPropertyKey dependentProperty)
            {
                return dependentProperties.Contains(dependentProperty);
            }

            internal void Add([NotNull] DependencyPropertyKey dependentProperty,
                             [NotNull] IEnumerable<Path.BasePath> paths)
            {
                dependentProperties.Add(dependentProperty);

                foreach (var path in paths)
                {
                    if (pathToDependentProperties.Contains(path, dependentProperty))
                        throw new Exception(string.Format("Dependence of property '{0}' from path '{1}' already registered.", dependentProperty, path));

                    pathToDependentProperties.Add(path, dependentProperty);
                    pathsList.Add(path);
                }
            }
            #endregion

            #region Props
            internal ICollection<DependencyPropertyKey> this[[NotNull] Path.BasePath path]
            {
                get { return pathToDependentProperties[path]; }
            }

            internal IEnumerable<DependencyPropertyKey> DependentProperties
            {
                get { return dependentProperties; }
            }

            internal IEnumerable<Path.BasePath> Paths
            {
                get { return pathsList; }
            }
            #endregion
        }
    }
}
