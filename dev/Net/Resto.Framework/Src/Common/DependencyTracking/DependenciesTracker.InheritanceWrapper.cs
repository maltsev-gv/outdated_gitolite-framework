using System;
using System.Windows;
using JetBrains.Annotations;
using Resto.Framework.Common.ObjectPaths;

namespace Resto.Framework.Common.DependencyTracking
{
    /// <summary>
    /// Обёртка над <see cref="DependenciesTracker{T}"/> для использования в наследниках
    /// </summary>
    public interface IDependenciesTrackerInheritanceWrapper<TDerived> where TDerived : DependencyObject
    {
        /// <summary>
        /// Зарегистрировать объект <paramref name="dependencyObject"/> на уровне класса <typeparamref name="TDerived"/>
        /// </summary>
        void Register([NotNull] TDerived dependencyObject);

        /// <summary>
        /// Разрегистрировать объект <paramref name="dependencyObject"/> на уровне класса <typeparamref name="TDerived"/>
        /// </summary>
        void UnRegister([NotNull] TDerived dependencyObject);

        /// <summary>
        /// Проверяет, зарегистрирован ли объект <paramref name="dependencyObject"/> на уровне класса <typeparamref name="TDerived"/>
        /// </summary>
        bool IsRegistered([NotNull] TDerived dependencyObject);

        /// <summary>
        /// Проверяет, зарегистрирован ли объект <paramref name="dependencyObject"/> на всех уровнях иерархии
        /// </summary>
        bool IsCompletelyRegistered([NotNull] TDerived dependencyObject);

        /// <summary>
        /// Проверяет, отслеживаются ли изменения свойств объекта <paramref name="dependencyObject"/>
        /// </summary>
        bool IsTracking([NotNull] TDerived dependencyObject);

        /// <summary>
        /// Проверяет, приостановлено ли отслеживание изменений свойств объекта <paramref name="dependencyObject"/> 
        /// </summary>
        /// <remarks>
        /// Приостановить отслеживание изменений свойств для объекта можно с помощью метода <see cref="WithoutTrackingOf"/>
        /// </remarks>
        bool IsPaused([NotNull] TDerived dependencyObject);

        /// <summary>
        /// На время приостанавливает ослеживание объекта <paramref name="obj"/>.<br/>
        /// </summary>
        /// <returns>
        /// Объект, при вызове метода <see cref="IDisposable.Dispose"/> которого
        /// возобновляется ослеживание объекта <paramref name="obj"/>
        /// </returns>
        /// <remarks>
        /// Метод удобно использовать при необходимости массового изменения данных в объектах:
        /// изменения заворачиваются в конструкцию <c>using (...) {}</c>.
        /// </remarks>
        IDisposable WithoutTrackingOf([NotNull] TDerived obj);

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
        /// <see cref="IDependenciesTrackerInheritanceWrapper{TDerived}"/> для fluent-синтаксиса
        /// </returns>
        IDependenciesTrackerInheritanceWrapper<TDerived> AddDependency<TProp>(
            [NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<TDerived, TProp> evaluator, [NotNull] ObjectPath.Path path,
            [NotNull] params ObjectPath.Path[] paths);

        /// <summary>
        /// Переопределяет формулу расчёта и добавляет дополнительные пути
        /// для зависимости свойства <paramref name="dependentProperty"/>, заданной в одном из базовых классов <typeparamref name="TDerived"/>.
        /// </summary>
        /// <typeparam name="TProp">Тип зависимого свойства</typeparam>
        /// <param name="dependentProperty">Зависимое свойство</param>
        /// <param name="evaluator">
        /// Функция, вычисляющая значение зависимого свойства
        /// </param>
        /// <param name="additionalPaths">
        /// Дополнительные пути. Если их задано несколько, то они объединяются методом <see cref="ObjectPath.Merge(System.Collections.Generic.IEnumerable{Resto.Framework.Common.ObjectPaths.ObjectPath.Path})"/>
        /// </param>
        /// <returns>
        /// <see cref="IDependenciesTrackerInheritanceWrapper{TDerived}"/> для fluent-синтаксиса
        /// </returns>
        IDependenciesTrackerInheritanceWrapper<TDerived> OverrideDependency<TProp>(
            [NotNull] DependencyPropertyKey dependentProperty,
            [NotNull] Func<TDerived, Func<TProp>, TProp> evaluator, [NotNull] params ObjectPath.Path[] additionalPaths);
    }

    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        public IDependenciesTrackerInheritanceWrapper<TDerived> GetWrapperFor<TDerived>() where TDerived : T
        {
            if (typeof(TDerived) == typeof(T))
                throw new InvalidOperationException(string.Format("Type TDerived ({0}) must be inheritor of type T ({1}), not the same type", typeof(TDerived), typeof(T)));


            var node = tree.GetInheritorNodeFor<TDerived>();
            if (node != null)
                return node.GetWrapper<TDerived>();

            tree.VerifyCanAddNodeFor<TDerived>();
            InvalidateRecalculationCaches();
            return tree.AddNode(new InheritanceWrapper<TDerived>(this)).GetWrapper<TDerived>();
        }

        private sealed class InheritanceWrapper<TDerived> : IDependenciesTrackerInheritanceWrapper<TDerived> where TDerived : T
        {
            #region Fields
            private readonly DependenciesTracker<T> tracker;
            #endregion

            #region Ctor
            internal InheritanceWrapper([NotNull] DependenciesTracker<T> tracker)
            {
                this.tracker = tracker;
            }
            #endregion

            #region Props
            private InheritanceTree.TypeNode Node
            {
                get { return tracker.tree.GetInheritorNodeFor<TDerived>(); }
            }
            #endregion

            #region Implementation of IDependenciesTrackerInheritanceWrapper<TDerived>
            #region Registration
            public void Register([NotNull] TDerived dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");
                if (Node.RegisteredObjects.Contains(dependencyObject))
                    throw new InvalidOperationException("Object already registered");

                tracker.Register(dependencyObject);
            }

            public void UnRegister([NotNull] TDerived dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");
                if (!Node.RegisteredObjects.Contains(dependencyObject))
                    throw new InvalidOperationException("Object not registered");

                tracker.UnRegister(dependencyObject);
            }

            public bool IsRegistered(TDerived dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");

                return Node.RegisteredObjects.Contains(dependencyObject);
            }

            public bool IsCompletelyRegistered(TDerived dependencyObject)
            {
                return tracker.IsCompletelyRegistered(dependencyObject);
            }
            #endregion

            #region Tracking
            public bool IsTracking(TDerived dependencyObject)
            {
                return tracker.IsTracking(dependencyObject);
            }

            public IDisposable WithoutTrackingOf(TDerived obj)
            {
                if (obj == null)
                    throw new ArgumentNullException("obj");

                return new WithoutTrackingOfHelper<TDerived>(tracker, obj);
            }

            public bool IsPaused(TDerived dependencyObject)
            {
                return tracker.IsPaused(dependencyObject);
            }
            #endregion

            #region Add/Override Dependency
            public IDependenciesTrackerInheritanceWrapper<TDerived> AddDependency<TProp>(
                [NotNull] DependencyPropertyKey dependentProperty,
                [NotNull] Func<TDerived, TProp> evaluator, [NotNull] ObjectPath.Path path,
                [NotNull] params ObjectPath.Path[] paths)
            {
                tracker.AddDependency(dependentProperty, evaluator, path, paths);
                return this;
            }

            public IDependenciesTrackerInheritanceWrapper<TDerived> OverrideDependency<TProp>(
                [NotNull] DependencyPropertyKey dependentProperty,
                [NotNull] Func<TDerived, Func<TProp>, TProp> evaluator, [NotNull] params ObjectPath.Path[] additionalPaths)
            {
                if (dependentProperty == null)
                    throw new ArgumentNullException("dependentProperty");
                if (evaluator == null)
                    throw new ArgumentNullException("evaluator");
                if (additionalPaths == null)
                    throw new ArgumentNullException("additionalPaths");

                if (typeof(TProp) != dependentProperty.DependencyProperty.PropertyType)
                {
                    throw new ArgumentException(string.Format("Type of evaluator ('{0}') is not the same as the type of dependent property ('{1}').",
                                                              typeof(TProp), dependentProperty.DependencyProperty.PropertyType), "evaluator");
                }

                tracker.tree.VerifyCanOverrideDependency<TDerived>(dependentProperty);
                tracker.InvalidateRecalculationCaches();
                var path = additionalPaths.Length == 0
                    ? null 
                    : additionalPaths.Length == 1 
                        ? additionalPaths[0]
                        : ObjectPath.Merge(additionalPaths);

                Node.PropsDepsMapping
                    .Add(dependentProperty, path,
                         new DependentPropertyEvaluator((obj, baseValueLazy) => evaluator((TDerived)obj, () => (TProp)baseValueLazy()), Node));

                return this;
            }
            #endregion
            #endregion
        }
    }
}