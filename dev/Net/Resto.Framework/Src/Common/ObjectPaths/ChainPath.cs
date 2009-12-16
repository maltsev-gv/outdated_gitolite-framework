using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.ObjectPaths
{
    public static partial class ObjectPath
    {
        private sealed class ChainPath : ComplexPath, IChainPathItem
        {
            #region Fields
            private readonly IChainPathItem head;
            private readonly IChainPathItem tail;
            #endregion

            #region Ctor
            private ChainPath([NotNull] IChainPathItem head, [NotNull] LinkPath tail)
                : base(new[]{(Path)head, tail})
            {
                this.head = head;
                this.tail = tail;

                head.AddChild(tail);
            }

            internal ChainPath([NotNull] LinkPath head, [NotNull] LinkPath tail)
                : this((IChainPathItem)head, tail)
            {}

            private ChainPath([NotNull] ChainPath head, [NotNull] LinkPath tail)
                : this((IChainPathItem)head, tail)
            {}
            #endregion

            #region Props
            protected internal override Path Root
            {
                get { return head.Root; }
            }
            #endregion

            #region Public Methods
            public override Path Combine<T>([NotNull] Func<T, INotifyCollectionChanged> collectionAccessor)
            {
                return CombineWith(new DependencyObjectToINotifyCollectionChangedPath<T>(collectionAccessor));
            }

            public override Path Combine([NotNull] DependencyProperty dependencyProperty)
            {
                return CombineWith(new DependencyObjectToDependencyPropertyPath(dependencyProperty));
            }

            public override Path Combine<T>([NotNull] Func<T, object> objectAccessor)
            {
                return CombineWith(new DependencyObjectToDependencyObjectPath<T>(objectAccessor));
            }

            public override void StartTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");

                head.Root.StartTrackingChanges(dependencyObject);
            }

            public override void StopTrackingChanges([NotNull] DependencyObject dependencyObject)
            {
                if (dependencyObject == null)
                    throw new ArgumentNullException("dependencyObject");

                head.Root.StopTrackingChanges(dependencyObject);
            }
            #endregion

            #region Methods
            private Path CombineWith([NotNull] LinkPath linkPath)
            {
                return new ChainPath(this, linkPath);
            }

            protected internal override IEnumerable<Path> GetLinkPaths()
            {
                return Paths.SelectMany(p => p.GetLinkPaths());
            }
            #endregion

            #region IChainPathItem Implementation
            void IChainPathItem.AddChild(LinkPath path)
            {
                tail.AddChild(path);
            }

            LinkPath IChainPathItem.Root
            {
                get { return head.Root; }
            }
            #endregion
        }
    }
}