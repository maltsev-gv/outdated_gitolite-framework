using System;
using System.Reactive.Linq;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.ObjectPaths
{
    public sealed class ObjectPathObservable<T> : IObservable<T> where T : class
    {
        #region Fields
        private readonly ObjectPath.Path path;
        private readonly IObservable<T> pathObservable;
        #endregion

        #region Ctor
        public ObjectPathObservable([NotNull] ObjectPath.Path path)
        {
            if (path == null)
                throw new ArgumentNullException("path");

            this.path = path;

            pathObservable = Observable.FromEventPattern<PathDataChangedHandler, EventArgs<DependencyObject>>(
                    handler => (sender, obj) => handler(sender, new EventArgs<DependencyObject>(obj)),
                    handler => { path.PathDataChanged += handler; },
                    handler => { path.PathDataChanged -= handler; })
                .Select(args => (object)(args.EventArgs.Value))
                .Cast<T>();
        }
        #endregion

        #region IObservable Implementation
        public IDisposable Subscribe(IObserver<T> observer)
        {
            return pathObservable.Subscribe(observer);
        }
        #endregion

        #region Methods
        public void StartTrackingChanges([NotNull] T obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");

            var depObj = obj as DependencyObject;
            if (depObj == null)
                throw new ArgumentOutOfRangeException("obj", obj, "object must be dependencyObject");

            path.StartTrackingChanges(depObj);
        }

        public void StopTrackingChanges([NotNull] T obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");

            var depObj = obj as DependencyObject;
            if (depObj == null)
                throw new ArgumentOutOfRangeException("obj", obj, "object must be dependencyObject");

            path.StopTrackingChanges(depObj);
        }
        #endregion
    }
}