using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common.ObjectPaths
{
    /// <summary>
    /// Делегат для события <see cref="ObjectPath.Path.PathDataChanged"/>.
    /// </summary>
    /// <param name="path">Путь, в котором произошло изменение данных</param>
    /// <param name="dependencyObject">Корневой объект, от которого идёт путь и для данных которого произошло изменение</param>
    public delegate void PathDataChangedHandler(ObjectPath.Path path, DependencyObject dependencyObject);

    public static partial class ObjectPath
    {
        public abstract class Path
        {
            #region Fields
            private readonly CountingHashSet<PathDataChangedHandler> handlers =
                new CountingHashSet<PathDataChangedHandler>();
            #endregion

            #region Props
            protected internal abstract Path Root { get; }
            #endregion

            #region Methods
            protected internal abstract IEnumerable<Path> GetLinkPaths();

            protected bool Subscribe([NotNull] PathDataChangedHandler handler)
            {
                if (handler == null)
                    throw new ArgumentNullException("handler");

                var isEmpty = handlers.Count == 0;

                handlers.AddOne(handler);

                return isEmpty;
            }

            protected bool UnSubscribe([NotNull] PathDataChangedHandler handler)
            {
                if (handler == null)
                    throw new ArgumentNullException("handler");

                handlers.RemoveOne(handler);

                return handlers.Count == 0;
            }

            protected virtual void OnPathDataChanged([NotNull] DependencyObject dependencyObject)
            {
                Debug.Assert(dependencyObject != null);

                var handlersCopy = handlers.ToList();

                foreach (var handler in handlersCopy)
                {
                    handler(this, dependencyObject);
                }
            }
            #endregion

            #region Public Methods
            /// <summary>
            /// Создаёт путь, полученный продолжением текущего пути путём, полученным вызовом метода
            /// <see cref="ObjectPath.Create{T}(System.Func{T,System.Collections.Specialized.INotifyCollectionChanged})"/>
            /// </summary>
            /// <returns>Созданный путь</returns>
            public abstract Path Combine<T>([NotNull] Func<T, INotifyCollectionChanged> collectionAccessor);

            /// <summary>
            /// Создаёт путь, полученный продолжением текущего пути путём, полученным вызовом метода
            /// <see cref="ObjectPath.Create"/>
            /// </summary>
            /// <returns>Созданный путь</returns>
            public abstract Path Combine([NotNull] DependencyProperty dependencyProperty);

            /// <summary>
            /// Создаёт путь, полученный продолжением текущего пути путём, полученным вызовом метода
            /// <see cref="ObjectPath.Create{T}(System.Func{T,object})"/>
            /// </summary>
            /// <returns>Созданный путь</returns>
            public abstract Path Combine<T>([NotNull] Func<T, object> objectAccessor);


            /// <summary>
            /// Начинает отслеживать изменения данных в пути для объекта <paramref name="dependencyObject"/>.<br/>
            /// Метод для одного и того же объекта можно вызывать несколько раз;
            /// для каждого вызова необходим парный вызов <see cref="StopTrackingChanges"/>.
            /// </summary>
            /// <param name="dependencyObject">
            /// Объект, для которого нужно начать отслеживать изменения.
            /// </param>
            /// <remarks>
            /// Отслеживание изменений начинается при первом вызове метода для объекта.
            /// При повторном вызове с тем же объектом только увеличивается счётчик для объекта.
            /// </remarks>
            /// <seealso cref="StopTrackingChanges"/>
            public abstract void StartTrackingChanges([NotNull] DependencyObject dependencyObject);

            /// <summary>
            /// Прекращает отслеживать изменения данных в пути для объекта <paramref name="dependencyObject"/>.<br/>
            /// Метод для одного и того же объекта нужно вызывать столько раз,
            /// сколько для этого объекта вызывался метод <see cref="StopTrackingChanges"/>.
            /// </summary>
            /// <param name="dependencyObject">
            /// Объект, для которого нужно прекратить отслеживание изменений.
            /// </param>
            /// <remarks>
            /// Отслеживание изменений прекращается при вызове, парном первому вызову <see cref="StartTrackingChanges"/>.
            /// </remarks>
            /// <seealso cref="StartTrackingChanges"/>
            public abstract void StopTrackingChanges([NotNull] DependencyObject dependencyObject);
            #endregion

            #region Events
            /// <summary>
            /// Событие, генерируемое в момент изменения данных в отслеживаемом пути
            /// </summary>
            public virtual event PathDataChangedHandler PathDataChanged
            {
                add { Subscribe(value); }
                remove { UnSubscribe(value); }
            }
            #endregion

            #region Operators
            public static implicit operator Path(DependencyProperty dependencyProperty)
            {
                return Create(dependencyProperty);
            }
            #endregion
        }
    }
}
