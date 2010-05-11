using System;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.DependencyTracking
{
    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        #region Inner Classes
        private struct WithoutTrackingOfHelper<TObj> : IDisposable where TObj : T
        {
            #region Fields
            private readonly DependenciesTracker<T> tracker;
            private readonly TObj trackingObject;
            #endregion

            internal WithoutTrackingOfHelper([NotNull] DependenciesTracker<T> tracker,
                [NotNull] TObj trackingObject)
            {
                tracker.PauseTrackingOf(trackingObject);
                
                this.tracker = tracker;
                this.trackingObject = trackingObject;
            }

            public void Dispose()
            {
                tracker.ResumeTrackingOf(trackingObject);
            }
        }
        #endregion

        #region Methods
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
        public IDisposable WithoutTrackingOf([NotNull] T obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");

            return new WithoutTrackingOfHelper<T>(this, obj);
        }
        #endregion
    }
}