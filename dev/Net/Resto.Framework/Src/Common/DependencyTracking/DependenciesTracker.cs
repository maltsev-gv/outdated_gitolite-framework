using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using Resto.Framework.Common.ObjectPaths;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking
{
    /// <summary>
    /// Класс для автоматического пересчёта значений свойств, зависящих от других свойств и объектов.
    /// </summary>
    /// <typeparam name="T">Тип объекта, свойства которого пересчитываются</typeparam>
    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        #region Fields
        private readonly PropertiesDependenciesMapping propertiesDependenciesMapping = new PropertiesDependenciesMapping();
        private readonly Dictionary<DependencyPropertyKey, Func<T, object>> evaluators =
            new Dictionary<DependencyPropertyKey, Func<T, object>>();
        private readonly CountingHashSet<T> registeredObjects = new CountingHashSet<T>();
        #endregion

        #region Public Methods
        /// <summary>
        /// Зарегистрировать объект для автоматического пересчёта свойств.
        /// </summary>
        /// <param name="dependencyObject">Регистрируемый объект</param>
        /// <returns>
        /// <c>true</c>, если объект регистрируется впервые,
        /// <c>false</c> — если объект уже регистрировался и не был разрегистрирован
        /// </returns>
        /// <seealso cref="UnRegister"/>
        public bool Register([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");

            if (registeredObjects.Count == 0)
            {
                foreach (var path in propertiesDependenciesMapping.Paths)
                    path.PathDataChanged += PathDataChanged;
            }

            if (registeredObjects.AddOne(dependencyObject) > 1)
                return false;

            foreach (var path in propertiesDependenciesMapping.Paths)
                path.StartTrackingChanges(dependencyObject);

            CalculateAndSetDependentPropertiesValuesFor(dependencyObject);
            return true;
        }

        /// <summary>
        /// Разрегистрировать объект, прекратить для него пересчёт свойств
        /// </summary>
        /// <param name="dependencyObject">Разрегистрируемый объект</param>
        /// <returns>
        /// <c>true</c>, если вызов был парным первому вызову <see cref="Register"/> для этого объекта,
        /// <c>false</c> — в противном случае
        /// </returns>
        /// <seealso cref="Register"/>
        public bool UnRegister([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");

            if (registeredObjects.RemoveOne(dependencyObject) > 0)
                return false;

            foreach (var path in propertiesDependenciesMapping.Paths)
                path.StopTrackingChanges(dependencyObject);

            if (registeredObjects.Count == 0)
            {
                foreach (var path in propertiesDependenciesMapping.Paths)
                    path.PathDataChanged -= PathDataChanged;
            }

            return true;
        }

        /// <summary>
        /// Регистрирует зависимость свойства <paramref name="dependentProperty"/>
        /// от пути <paramref name="path"/>.
        /// </summary>
        /// <typeparam name="TProp">Тип зависимого свойства</typeparam>
        /// <param name="dependentProperty">Зависимое свойство</param>
        /// <param name="evaluator">Функция, вычисляющая значение зависимого свойства</param>
        /// <param name="path">Путь, от изменения данных в котором зависит свойство</param>
        /// <param name="paths">
        /// Дополнительные пути. Если заданы, объединяются с <paramref name="path"/> методом <see cref="ObjectPath.Merge"/>
        /// </param>
        /// <returns>
        /// <see cref="DependenciesTracker{T}"/> для fluent-синтаксиса
        /// </returns>
        public DependenciesTracker<T> AddDependency<TProp>([NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<T, TProp> evaluator, [NotNull] ObjectPath.Path path, [NotNull] params ObjectPath.Path[] paths)
        {
            if (path == null)
                throw new ArgumentNullException("path");
            if (paths == null)
                throw new ArgumentNullException("paths");

            return AddDependency(dependentProperty, evaluator, paths.Length == 0 ? path : ObjectPath.Merge(paths.SequenceAddFirst(path)));
        }
        #endregion

        #region Private Methods
        private DependenciesTracker<T> AddDependency<TProp>([NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<T, TProp> evaluator, [NotNull] ObjectPath.Path path)
        {
            if (dependentProperty == null)
                throw new ArgumentNullException("dependentProperty");
            if (evaluator == null)
                throw new ArgumentNullException("evaluator");
            if (path == null)
                throw new ArgumentNullException("path");

            if (typeof(TProp) != dependentProperty.DependencyProperty.PropertyType)
            {
                throw new ArgumentException(string.Format("Type of evaluator ('{0}') is not the same as the type of dependent property ('{1}').",
                                                          typeof(TProp), dependentProperty.DependencyProperty.PropertyType), "evaluator");
            }

            if (propertiesDependenciesMapping.ContainsProperty(dependentProperty))
                throw new ArgumentException(string.Format("Dependencies of property '{0}' already added.", dependentProperty), "dependentProperty");

            if (registeredObjects.Count > 0)
                throw new InvalidOperationException("Cannot add dependency while at least one object already registered.");

            propertiesDependenciesMapping.Add(dependentProperty, path);
            evaluators.Add(dependentProperty, dependencyObject => (object)evaluator(dependencyObject));

            return this;
        }

        private int UnRegisterAllRegistrations([NotNull] T dependencyObject)
        {
            Debug.Assert(dependencyObject != null);

            var registrationCount = registeredObjects.CountOf(dependencyObject);
            if (registrationCount == 0)
                return 0;

            registeredObjects.Remove(dependencyObject);

            foreach (var path in propertiesDependenciesMapping.Paths)
                path.StopTrackingChanges(dependencyObject);

            if (registeredObjects.Count == 0)
            {
                foreach (var path in propertiesDependenciesMapping.Paths)
                    path.PathDataChanged -= PathDataChanged;
            }

            return registrationCount;
        }

        private void Register([NotNull] T dependencyObject, int registrationsCount)
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(registrationsCount > 0);

            if (registeredObjects.Count == 0)
            {
                foreach (var path in propertiesDependenciesMapping.Paths)
                    path.PathDataChanged += PathDataChanged;
            }

            registeredObjects.Add(dependencyObject, registrationsCount);

            foreach (var path in propertiesDependenciesMapping.Paths)
                path.StartTrackingChanges(dependencyObject);

            CalculateAndSetDependentPropertiesValuesFor(dependencyObject);
        }

        private void PathDataChanged(ObjectPath.Path path, DependencyObject dependencyObject)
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
