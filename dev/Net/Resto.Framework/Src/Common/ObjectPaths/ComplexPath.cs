using System;
using System.Collections.Generic;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private abstract class ComplexPath : Path
        {
            #region Fields
            protected readonly List<Path> Paths;
            #endregion

            #region Ctor
            protected ComplexPath([NotNull] IEnumerable<Path> paths)
            {
                if (paths == null)
                    throw new ArgumentNullException("paths");

                Paths = new List<Path>(paths);

                if (Paths.Count < 2)
                    throw new ArgumentException("Paths collection must contains at least 2 paths", "paths");
            }
            #endregion

            #region Methods
            private void PathDataChangedHandler(Path path, DependencyObject dependencyObject)
            {
                OnPathDataChanged(dependencyObject);
            }
            #endregion

            #region Events
            public sealed override event PathDataChangedHandler PathDataChanged
            {
                add
                {
                    if (!Subscribe(value))
                        return;

                    foreach (var path in GetLinkPaths())
                    {
                        path.PathDataChanged += PathDataChangedHandler;
                    }
                }
                remove
                {
                    if (!UnSubscribe(value))
                        return;

                    foreach (var path in GetLinkPaths())
                    {
                        path.PathDataChanged -= PathDataChangedHandler;
                    }
                }
            }
            #endregion
        }
    }
}
