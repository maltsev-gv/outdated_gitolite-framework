using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Resto.Framework.Common.DependencyTracking.Paths;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking
{
    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        #region Fields
        private readonly PropertiesDependenciesMapping propertiesDependenciesMapping = new PropertiesDependenciesMapping();
        private readonly Dictionary<DependencyPropertyKey, Func<T, object>> evaluators =
            new Dictionary<DependencyPropertyKey, Func<T, object>>();
        private readonly HashSet<T> registeredObjects = new HashSet<T>();
        #endregion

        #region Public Methods
        public void Register([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");
            if (registeredObjects.Contains(dependencyObject))
                throw new ArgumentException("Object already registered.", "dependencyObject");


            registeredObjects.Add(dependencyObject);
            Subscribe(dependencyObject);
            CalculateAndSetDependentPropertiesValuesFor(dependencyObject);
        }

        public void UnRegister([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");
            if (!registeredObjects.Contains(dependencyObject))
                throw new ArgumentException("Object not registered.", "dependencyObject");


            Unsubscribe(dependencyObject);
            registeredObjects.Remove(dependencyObject);
        }

        public DependenciesTracker<T> AddDependency<TProp>([NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<T, TProp> evaluator, [NotNull] Path.BasePath path)
        {
            AddDependency(dependentProperty, evaluator, Enumerable.Repeat(path, 1));
            return this;
        }

        public DependenciesTracker<T> AddDependency<TProp>([NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<T, TProp> evaluator, [NotNull] Path.BasePath path, [NotNull] params Path.BasePath[] paths)
        {
            if (paths == null)
                throw new ArgumentNullException("path");
            if (paths.Length == 0)
                throw new ArgumentException("Paths is empty.", "paths");

            AddDependency(dependentProperty, evaluator, Enumerable.Repeat(path, 1).Concat(paths));
            return this;
        }
        #endregion

        #region Private Methods
        private void AddDependency<TProp>([NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<T, TProp> evaluator, [NotNull] IEnumerable<Path.BasePath> paths)
        {
            if (dependentProperty == null)
                throw new ArgumentNullException("dependentProperty");
            if (evaluator == null)
                throw new ArgumentNullException("evaluator");

            if (typeof(TProp) != dependentProperty.DependencyProperty.PropertyType)
            {
                throw new ArgumentException(string.Format("Type of evaluator ('{0}') is not the same as the type of dependent property ('{1}').",
                                                          typeof(TProp), dependentProperty.DependencyProperty.PropertyType), "evaluator");
            }

            if (propertiesDependenciesMapping.Contains(dependentProperty))
                throw new ArgumentException(string.Format("Dependencies of property '{0}' already added.", dependentProperty), "dependentProperty");

            if (registeredObjects.Count > 0)
                throw new InvalidOperationException("Can not add dependency while at least one object already registered.");

            propertiesDependenciesMapping.Add(dependentProperty, paths);
            evaluators.Add(dependentProperty, dependencyObject => (object)evaluator(dependencyObject));

            foreach (var path in paths)
            {
                if (path == null)
                    throw new ArgumentException("Paths contains null item.", "paths");

                path.PathDataChanged += PathDataChanged;
            }
        }

        private void Subscribe([NotNull] T dependencyObject)
        {
            foreach (var path in propertiesDependenciesMapping.Paths)
            {
                path.StartTrackingChanges(dependencyObject);
            }
        }

        private void Unsubscribe([NotNull] T dependencyObject)
        {
            foreach (var path in propertiesDependenciesMapping.Paths)
            {
                path.StopTrackingChanges(dependencyObject);
            }
        }
        
        private void PathDataChanged(DependencyObject dependencyObject, Path.BasePath path)
        {
            var obj = (T)dependencyObject;

            foreach (var dependentProperty in propertiesDependenciesMapping[path])
            {
                dependencyObject.SetValue(dependentProperty, evaluators[dependentProperty](obj));
            }
        }

        private void CalculateAndSetDependentPropertiesValuesFor(T dependencyObject)
        {
            foreach (var dependentProperty in propertiesDependenciesMapping.DependentProperties)
            {
                dependencyObject.SetValue(dependentProperty, evaluators[dependentProperty](dependencyObject));
            }
        }
        #endregion
    }
}
