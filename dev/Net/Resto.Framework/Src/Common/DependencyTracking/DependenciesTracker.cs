using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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
        private readonly InheritanceTree tree = new InheritanceTree();
        private readonly HashSet<T> completelyRegisteredObjects = new HashSet<T>();
        private readonly CountingHashSet<T> pausedObjects = new CountingHashSet<T>();
        #endregion

        #region Public Methods
        /// <summary>
        /// Зарегистрировать объект <paramref name="dependencyObject"/> на уровне класса <typeparamref name="T"/>
        /// </summary>
        public void Register([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");
            if (Node.RegisteredObjects.Contains(dependencyObject))
                throw new InvalidOperationException("Object already registered");

            Register<T>(dependencyObject);
        }

        /// <summary>
        /// Разрегистрировать объект <paramref name="dependencyObject"/> на уровне класса <typeparamref name="T"/>
        /// </summary>
        public void UnRegister([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");
            if (!Node.RegisteredObjects.Contains(dependencyObject))
                throw new InvalidOperationException("Object not registered");

            UnRegister<T>(dependencyObject);
        }

        /// <summary>
        /// Проверяет, зарегистрирован ли объек <paramref name="dependencyObject"/>т на уровне класса <typeparamref name="T"/>
        /// </summary>
        public bool IsRegistered([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");

            return Node.RegisteredObjects.Contains(dependencyObject);
        }

        /// <summary>
        /// Проверяет, зарегистрирован ли объект <paramref name="dependencyObject"/> на всех уровнях иерархии
        /// </summary>
        public bool IsCompletelyRegistered([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");

            return completelyRegisteredObjects.Contains(dependencyObject);
        }

        /// <summary>
        /// Проверяет, отслеживаются ли изменения свойств объекта <paramref name="dependencyObject"/>
        /// </summary>
        public bool IsTracking([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");

            return !pausedObjects.Contains(dependencyObject) && completelyRegisteredObjects.Contains(dependencyObject);
        }

        /// <summary>
        /// Проверяет, приостановлено ли отслеживание изменений свойств объекта <paramref name="dependencyObject"/> 
        /// </summary>
        /// <remarks>
        /// Приостановить отслеживание изменений свойств для объекта можно с помощью метода <see cref="WithoutTrackingOf"/>
        /// </remarks>
        public bool IsPaused([NotNull] T dependencyObject)
        {
            if (dependencyObject == null)
                throw new ArgumentNullException("dependencyObject");

            return pausedObjects.Contains(dependencyObject) && completelyRegisteredObjects.Contains(dependencyObject);
        }

        /// <summary>
        /// Регистрирует зависимость свойства <paramref name="dependentProperty"/>
        /// от путей <paramref name="path"/> и <paramref name="paths"/>.
        /// </summary>
        /// <typeparam name="TProp">Тип зависимого свойства</typeparam>
        /// <param name="dependentProperty">Зависимое свойство</param>
        /// <param name="evaluator">
        /// Функция, вычисляющая значение зависимого свойства
        /// </param>
        /// <param name="path">Путь, от изменения данных в котором зависит свойство</param>
        /// <param name="paths">
        /// Дополнительные пути. Если заданы, объединяются с <paramref name="path"/> методом <see cref="ObjectPath.Merge(System.Collections.Generic.IEnumerable{Resto.Framework.Common.ObjectPaths.ObjectPath.Path})"/>
        /// </param>
        /// <returns>
        /// <see cref="DependenciesTracker{T}"/> для fluent-синтаксиса
        /// </returns>
        public DependenciesTracker<T> AddDependency<TProp>([NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<T, TProp> evaluator, [NotNull] ObjectPath.Path path, [NotNull] params ObjectPath.Path[] paths)
        {
            AddDependency<T, TProp>(dependentProperty, evaluator, path, paths);
            return this;
        }
        #endregion

        #region Private Methods And Props
        private InheritanceTree.TypeNode Node
        {
            get { return tree.Root; }
        }

        private void AddDependency<TObj, TProp>([NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<TObj, TProp> evaluator, [NotNull] ObjectPath.Path path, [NotNull] ObjectPath.Path[] paths) where TObj : T
        {
            if (dependentProperty == null)
                throw new ArgumentNullException("dependentProperty");
            if (evaluator == null)
                throw new ArgumentNullException("evaluator");
            if (path == null)
                throw new ArgumentNullException("path");
            if (paths == null)
                throw new ArgumentNullException("paths");

            if (typeof(TProp) != dependentProperty.DependencyProperty.PropertyType)
            {
                throw new ArgumentException(string.Format("Type of evaluator ('{0}') is not the same as the type of dependent property ('{1}').",
                                                          typeof(TProp), dependentProperty.DependencyProperty.PropertyType), "evaluator");
            }

            tree.VerifyCanAddDependency<TObj>(dependentProperty);

            tree.GetNodeFor<TObj>().PropsDepsMapping
                .Add(dependentProperty, paths.Length == 0 ? path : ObjectPath.Merge(paths.SequenceAddFirst(path)),
                     new DependentPropertyEvaluator(obj => evaluator((TObj)obj)));
        }

        private void Register<TObj>([NotNull] TObj dependencyObject) where TObj : T
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(!completelyRegisteredObjects.Contains(dependencyObject));

            var node = tree.GetNodeFor<TObj>();
            Debug.Assert(node != null);
            Debug.Assert(!node.RegisteredObjects.Contains(dependencyObject));

            if (node.RegisteredObjects.Count == 0)
                tree.VerifyCanRegisterObjectFor<TObj>();

            node.RegisteredObjects.Add(dependencyObject);

            if (node.RegisteredObjects.Count == 1)
            {
                foreach (var path in node.PropsDepsMapping.Paths)
                {
                    path.PathDataChanged += PathDataChanged;
                }
            }

            if (tree.IsObjectRegisteredOnAllLevelsOfHierarhy(dependencyObject))
            {
                completelyRegisteredObjects.Add(dependencyObject);
                if (!pausedObjects.Contains(dependencyObject))
                    StartTrackingOf(dependencyObject);
            }
        }

        private void UnRegister<TObj>([NotNull] TObj dependencyObject) where TObj : T
        {
            Debug.Assert(dependencyObject != null);

            var node = tree.GetNodeFor<TObj>();
            Debug.Assert(node != null);
            Debug.Assert(node.RegisteredObjects.Contains(dependencyObject));

            node.RegisteredObjects.Remove(dependencyObject);

            if (node.RegisteredObjects.Count == 0)
            {
                foreach (var path in node.PropsDepsMapping.Paths)
                {
                    path.PathDataChanged -= PathDataChanged;
                }
            }

            if (completelyRegisteredObjects.Remove(dependencyObject) && !pausedObjects.Contains(dependencyObject))
                StopTrackingOf(dependencyObject);

            Debug.Assert(!completelyRegisteredObjects.Contains(dependencyObject));
        }

        private void PauseTrackingOf<TObj>([NotNull] TObj dependencyObject) where TObj : T
        {
            Debug.Assert(dependencyObject != null);

            if (pausedObjects.AddOne(dependencyObject) == 1 && completelyRegisteredObjects.Contains(dependencyObject))
                StopTrackingOf(dependencyObject);
        }

        private void ResumeTrackingOf<TObj>([NotNull] TObj dependencyObject) where TObj : T
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(pausedObjects.CountOf(dependencyObject) > 0);

            if (pausedObjects.RemoveOne(dependencyObject) == 0 && completelyRegisteredObjects.Contains(dependencyObject))
                StartTrackingOf(dependencyObject);
        }

        private void StartTrackingOf([NotNull] T dependencyObject)
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(completelyRegisteredObjects.Contains(dependencyObject));
            Debug.Assert(!pausedObjects.Contains(dependencyObject));


            var node = tree.GetNearestNodeForObject(dependencyObject);

            foreach (var path in node.WithAncestors.SelectMany(n => n.PropsDepsMapping.Paths))
            {
                path.StartTrackingChanges(dependencyObject);
            }

            RecalculateDependentPropertiesValues(dependencyObject, node, n => n.PropsDepsMapping.DependentProperties);
        }

        private void StopTrackingOf([NotNull] T dependencyObject)
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(pausedObjects.Contains(dependencyObject) || !completelyRegisteredObjects.Contains(dependencyObject));

            var node = tree.GetNearestNodeForObject(dependencyObject);

            foreach (var path in node.WithAncestors.SelectMany(n => n.PropsDepsMapping.Paths))
            {
                path.StopTrackingChanges(dependencyObject);
            }
        }

        private void PathDataChanged(ObjectPath.Path path, DependencyObject dependencyObject)
        {
            var obj = (T)dependencyObject;
            RecalculateDependentPropertiesValues(obj, tree.GetNearestNodeForObject(obj),
                n => n.PropsDepsMapping.ContainsPath(path) ? n.PropsDepsMapping[path] : Enumerable.Empty<DependencyPropertyKey>());
        }

        private static void RecalculateDependentPropertiesValues([NotNull] T dependencyObject, [NotNull] InheritanceTree.TypeNode node,
            [NotNull] Func<InheritanceTree.TypeNode, IEnumerable<DependencyPropertyKey>> dependentPropertiesAccessor)
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(node != null);
            Debug.Assert(dependentPropertiesAccessor != null);

            RecalculateDependentPropertiesValues(dependencyObject, node,
                new HashSet<DependencyPropertyKey>(node.WithAncestors.SelectMany(dependentPropertiesAccessor)));
        }

        private static void RecalculateDependentPropertiesValues([NotNull] T dependencyObject, [NotNull] InheritanceTree.TypeNode node,
            [NotNull] HashSet<DependencyPropertyKey> props)
        {
            Debug.Assert(dependencyObject != null);
            Debug.Assert(node != null);
            Debug.Assert(props != null);


            if (props.Count == 0)
                return;

            var propsToProcess = props.Intersect(node.PropsDepsMapping.DependentProperties).MemoizeAll();

            foreach (var dependentProperty in propsToProcess)
            {
                var evaluator = node.PropsDepsMapping[dependentProperty];
                if (evaluator.IsDeclaration)
                    evaluator.RecalculatePropertyValue(dependentProperty, dependencyObject);
                else
                    evaluator.RecalculatePropertyValue(dependentProperty, dependencyObject, node);
            }

            props.ExceptWith(propsToProcess);

            if (props.Count > 0)
            {
                Debug.Assert(!node.IsRoot);
                RecalculateDependentPropertiesValues(dependencyObject, node.Parent, props);
            }
        }
        #endregion
    }
}