using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows;
using JetBrains.Annotations;
using System.Linq;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private sealed class PathsComposition : ComplexPath
        {
            #region Ctor
            internal PathsComposition([NotNull] IEnumerable<Path> paths) 
                : base(paths)
            {}
            #endregion

            #region Props
            protected internal override Path Root
            {
                get { throw new NotSupportedException(); }
            }
            #endregion

            #region Public Methods
            public override Path Combine<T>(Func<T, INotifyCollectionChanged> collectionAccessor)
            {
                throw new NotSupportedException();
            }

            public override Path Combine(DependencyProperty dependencyProperty)
            {
                throw new NotSupportedException();
            }

            public override Path Combine<T>(Func<T, object> objectAccessor)
            {
                throw new NotSupportedException();
            }

            public override void StartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");

                foreach (var path in GetRootPaths().Distinct())
                {
                    path.StartTrackingChanges(dependencyObject);
                }
            }

            public override void StopTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");

                foreach (var path in GetRootPaths().Distinct())
                {
                    path.StopTrackingChanges(dependencyObject);
                }
            }
            #endregion

            #region Methods
            protected internal override IEnumerable<Path> GetLinkPaths()
            {
                return Paths.SelectMany(p => p.GetLinkPaths()).Distinct();
            }

            private IEnumerable<Path> GetRootPaths()
            {
                foreach (var path in Paths)
                {
                    if (path is PathsComposition)
                    {
                        foreach (var innerPath in ((PathsComposition)path).Paths)
                        {
                            yield return innerPath.Root;
                        }
                    }
                    else
                    {
                        yield return path.Root;
                    }
                }
            }
            #endregion
        }
    }
}
