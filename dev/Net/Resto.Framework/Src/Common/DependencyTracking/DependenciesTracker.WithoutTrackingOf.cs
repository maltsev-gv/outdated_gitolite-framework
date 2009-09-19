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
            private readonly DependenciesTracker<T> tracker;
            private readonly T trackingObject;

            public WithoutTrackingOfHelper([NotNull] DependenciesTracker<T> tracker, [NotNull] T trackingObject)
            {
                tracker.UnRegister(trackingObject);
                this.tracker = tracker;
                this.trackingObject = trackingObject;
            }

            public void Dispose()
            {
                tracker.Register(trackingObject);
            }
        }
        #endregion

        public IDisposable WithoutTrackingOf([NotNull] T obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");

            return new WithoutTrackingOfHelper(this, obj);
        }
    }
}
