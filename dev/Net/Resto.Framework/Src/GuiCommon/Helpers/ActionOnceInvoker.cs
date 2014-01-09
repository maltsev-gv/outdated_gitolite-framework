using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// <para>Класс, гарантирующий отсутствие "дублирующих" вызовов действия.</para>
    /// <para>Если в момент вызова <see cref="ActionOnceInvoker.Invoke"/> действие уже выполняется, то выполнение вновь переданного действия производиться не будет.</para>
    /// </summary>
    public class ActionOnceInvoker
    {
        private readonly object locker = new object();

        /// <summary>
        /// Признак выполнения действия в текущий момент
        /// </summary>
        private bool isExecuting = false;

        /// <summary>
        /// Выполняет переданное действие только в том случае, если в контексте данного экземпляра <see cref="ActionOnceInvoker"/> уже не осуществляется выполнение какого-либо действия
        /// </summary>
        /// <param name="action">Действие</param>
        /// <returns>true, если действие было вызвано и false в противном случае</returns>
        public bool Invoke([NotNull] Action action)
        {
            lock (locker)
            {
                if (isExecuting)
                {
                    return false;
                }

                isExecuting = true;
            }

            try
            {
                action();
            }
            finally 
            {
                lock (locker)
                {
                    isExecuting = false;
                }
            }

            return true;
        }
    }
}
