using System;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking
{
    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        #region Inner Classes
        private struct WithoutTrackingOfHelper : IDisposable
        {
            #region Fields
            private readonly DependenciesTracker<T> tracker;
            private readonly T trackingObject;
            private readonly bool requireRegisterForTrackingOnDispose;

            private readonly int registrationCount;
            #endregion

            internal WithoutTrackingOfHelper([NotNull] DependenciesTracker<T> tracker,
                [NotNull] T trackingObject, bool requireRegisterForTrackingOnDispose)
            {
                registrationCount = tracker.UnRegisterAllRegistrations(trackingObject);
                
                this.tracker = tracker;
                this.trackingObject = trackingObject;
                this.requireRegisterForTrackingOnDispose = requireRegisterForTrackingOnDispose;
            }

            public void Dispose()
            {
                if (registrationCount > 0)
                    tracker.Register(trackingObject, registrationCount);
                else if (requireRegisterForTrackingOnDispose)
                    tracker.Register(trackingObject);
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// На время отключает пересчёт свойств для объекта <paramref name="obj"/>.<br/>
        /// Если объект <paramref name="obj"/> был зарегистрирован на момент вызова метода,
        /// отслеживание и пересчёт свойств возобновляется при вызове <see cref="IDisposable.Dispose"/>
        /// для возвращаемого значения.
        /// </summary>
        /// <param name="obj">Объект, пресчёт свойств для которого нужно временно отключить</param>
        /// <returns>
        /// Объект, при вызове метода <see cref="IDisposable.Dispose"/> которого
        /// возобновляется пересчёт свойств для объекта <paramref name="obj"/>
        /// </returns>
        /// <remarks>
        /// Метод удобно использовать при необходимости массового изменения данных в объектах:
        /// изменения заворачиваются в конструкцию <c>using (...) {}</c>.
        /// </remarks>
        /// <seealso cref="WithoutTrackingOf(T,bool)"/>
        public IDisposable WithoutTrackingOf([NotNull] T obj)
        {
            return WithoutTrackingOf(obj, false);
        }

        /// <summary>
        /// На время отключает пересчёт свойств для объекта <paramref name="obj"/>.<br/>
        /// Если объект <paramref name="obj"/> был зарегистрирован на момент вызова метода
        /// или значение параметра <paramref name="requireRegisterForTrackingOnDispose"/> — <c>true</c>,
        /// отслеживание и пересчёт свойств возобновляется при вызове <see cref="IDisposable.Dispose"/>
        /// для возвращаемого значения.
        /// </summary>
        /// <param name="obj">Объект, пресчёт свойств для которого нужно временно отключить</param>
        /// <param name="requireRegisterForTrackingOnDispose">
        /// Требуется ли после вызова метода <see cref="IDisposable.Dispose"/> возвращаемого значения
        /// обязательная регистрация объекта <paramref name="obj"/> для пересчёта значений свойств,
        /// независимо от того был ли объект зарегистрирован на момент вызова метода.
        /// </param>
        /// <returns>
        /// Объект, при вызове метода <see cref="IDisposable.Dispose"/> которого
        /// возобновляется пересчёт свойств для объекта <paramref name="obj"/>
        /// </returns>
        /// <remarks>
        /// Метод удобно использовать при необходимости массового изменения данных в объектах:
        /// изменения заворачиваются в конструкцию <c>using (...) {}</c>.<br/>
        /// Значение <c>true</c> для параметра <paramref name="requireRegisterForTrackingOnDispose"/>
        /// удобно использовать в методе, который выполняет массовое обновление данных и
        /// одновременно используется для инициализации объекта.
        /// </remarks>
        /// <seealso cref="WithoutTrackingOf(T)"/>
        public IDisposable WithoutTrackingOf([NotNull] T obj, bool requireRegisterForTrackingOnDispose)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");

            return new WithoutTrackingOfHelper(this, obj, requireRegisterForTrackingOnDispose);
        }
        #endregion
    }
}
