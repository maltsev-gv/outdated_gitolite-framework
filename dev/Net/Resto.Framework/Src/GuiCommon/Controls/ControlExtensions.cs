using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Reactive.Disposables;
using System.Windows.Forms;
using JetBrains.Annotations;
using Resto.Framework.UI.Common;

namespace Resto.Framework.GuiCommon.Controls
{
    /// <summary>
    /// Класс содержит статические методы, позволяющие выполнять методы элементов управления в UI-потоке.
    /// http://csharpfeeds.com/post/2898/Control.Trifecta_InvokeRequired_IsHandleCreated_and_IsDisposed.aspx
    /// </summary>
    public static class ControlExtensions
    {
        private const string NullDelegateMessage = "Delegate cannot be null.";

        /// <summary>
        /// Временно приостанавливает работу логики представления для контрола (SuspendLayout + ResumeLayout).
        /// </summary>
        [NotNull]
        public static IDisposable WithoutLayout([NotNull] this Control control)
        {
            control.SuspendLayout();
            return Disposable.Create(control.ResumeLayout);
        }

        /// <summary>
        /// Возвращает набор контролов типа <typeparamref name="T"/>, дочерних для контрола <paramref name="parentControl"/> (ищет в глубину).
        /// </summary>
        /// <typeparam name="T">Тип контролов, которые необходимо найти</typeparam>
        /// <param name="parentControl">Родительский контрол</param>
        public static IEnumerable<T> GetChildControls<T>(this Control parentControl) where T : Control
        {
            foreach (Control control in parentControl.Controls)
            {
                if (control is T)
                    yield return (T) control;
                foreach (var descendant in control.GetChildControls<T>())
                {
                    yield return descendant;
                }
            }
        }

        /// <summary>
        /// Создаёт помощника для сохранения layout'а контрола <paramref name="control"/> с уникальным именем layout'а <paramref name="uniqueLayoutName"/>.
        /// </summary>
        /// <param name="control">Контрол, для которого сохраняется layout</param>
        /// <param name="uniqueLayoutName">Уникальное имя layout'а</param>
        [CanBeNull]
        public static BaseLayoutSaveHelper UpdateSettings(this Control control, [NotNull] string uniqueLayoutName)
        {
            using (control.WithoutLayout())
            {
                if (LayoutSaveHelperBuilder.Factory != null)
                {
                    return LayoutSaveHelperBuilder.CreateLayoutSaveHelper(
                        control,
                        null,
                        true,
                        uniqueLayoutName);
                }
            }
            return null;
        }

        /// <summary>
        /// <para>Выполняет указанный делегат в том потоке, которому принадлежит базовый дескриптор окна элемента управления.</para>
        /// <para>В отличие от <see cref="InvokeIfNeeded(Control, Action)"/>, делает это безусловно. Нужен только для упрощения записи.</para>
        /// </summary>
        /// <param name="control">Контрол</param>
        /// <param name="action">Действие</param>
        public static void InvokeAction(this Control control, Action action)
        {
            control.Invoke(action);
        }

        /// <summary>
        /// Выполняет указанный делегат в том потоке, которому принадлежит базовый дескриптор окна элемента управления.
        /// </summary>
        /// <param name="ctrl">
        /// Элемент управления.
        /// </param>
        /// <param name="doit">
        /// Делегат, содержащий метод, который требуется вызывать в контексте потока элемента управления. 
        /// Должен быть не Null.
        /// </param>
        public static void InvokeIfNeeded([CanBeNull] this Control ctrl, [NotNull] Action doit)
        {
            Contract.Requires(doit != null, NullDelegateMessage);
            if (ctrl == null)
            {
                doit();
            }
            else if (!ctrl.InvokeRequired)
            {
                if (ctrl.IsDisposed) return;

                doit();
            }
            else
            {
                ctrl.Invoke(doit);
            }
        }

        /// <summary>
        /// Выполняет указанный делегат в том потоке, которому принадлежит базовый дескриптор окна элемента управления.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ctrl">
        /// Элемент управления.
        /// </param>
        /// <param name="doit">
        /// Делегат, содержащий метод, который требуется вызывать в контексте потока элемента управления. 
        /// Должен быть не Null.
        /// </param>
        /// <param name="arg">
        /// Аргумент метода делегата.
        /// </param>
        public static void InvokeIfNeeded<T>([CanBeNull] this Control ctrl, [NotNull] Action<T> doit, T arg)
        {
            Contract.Requires(doit != null, NullDelegateMessage);

            if (ctrl == null)
            {
                doit(arg);
            }
            else if (ctrl.InvokeRequired)
            {
                ctrl.Invoke(doit, arg);
            }
            else
            {
                if (ctrl.IsDisposed) return;

                doit(arg);
            }
        }

        /// <summary>
        /// Выполняет указанный делегат в том потоке, которому принадлежит базовый дескриптор окна элемента управления.
        /// </summary>
        /// <typeparam name="TResult">
        /// Тип возвращаемого значения метода делегата.
        /// </typeparam>
        /// <param name="ctrl">
        /// Элемент управления.
        /// </param>
        /// <param name="doit">
        /// Делегат, содержащий метод, который требуется вызывать в контексте потока элемента управления. 
        /// Должен быть не Null.
        /// </param>
        /// <returns>
        /// Возвращаемое значение метода делегата.
        /// </returns>
        public static TResult InvokeIfNeeded<TResult>([CanBeNull] this Control ctrl, [NotNull] Func<TResult> doit)
        {
            Contract.Requires(doit != null, NullDelegateMessage);

            if (ctrl == null)
            {
                return doit();
            }
            else if (ctrl.InvokeRequired)
            {
                return (TResult) ctrl.Invoke(doit);
            }
            else
            {
                if (ctrl.IsDisposed) return default(TResult);

                return doit();
            }
        }

        /// <summary>
        /// Выполняет указанный делегат в том потоке, которому принадлежит базовый дескриптор окна элемента управления.
        /// </summary>
        /// <typeparam name="T">
        /// Тип аргумента метода делегата.
        /// </typeparam>
        /// <typeparam name="TResult">
        /// Тип возвращаемого значения метода делегата.
        /// </typeparam>
        /// <param name="ctrl">
        /// Элемент управления.
        /// </param>
        /// <param name="doit">
        /// Делегат, содержащий метод, который требуется вызывать в контексте потока элемента управления. 
        /// Должен быть не Null.
        /// </param>
        /// <param name="arg">
        /// Аргумент метода делегата.
        /// </param>
        /// <returns></returns>
        public static TResult InvokeIfNeeded<T, TResult>([CanBeNull] this Control ctrl, [NotNull] Func<T, TResult> doit, T arg)
            where TResult : class
        {
            Contract.Requires(doit != null, NullDelegateMessage);

            if (ctrl == null)
            {
                return doit(arg);
            }
            else if (ctrl.InvokeRequired)
            {
                return (TResult) ctrl.Invoke(doit, arg);
            }
            else
            {
                if (ctrl.IsDisposed) return default(TResult);

                return doit(arg);
            }
        }

        /// <summary>
        /// Возвращает все вложенные элементы управления переданного элемента, 
        /// их вложенные элементы управления (и т.д. до самого глубокого уровня вложенности) одной коллекцией.
        /// </summary>
        /// <typeparam name="TControl">
        /// Тип элементов управления (возвращаются только элементы управления заданного типа).
        /// </typeparam>
        /// <param name="control">Целевой элемент управления.</param>
        /// <param name="filter">Фильтр.</param>
        public static IEnumerable<TControl> GetNestedControls<TControl>(this Control control, Func<TControl, bool> filter = null)
            where TControl : Control
        {
            IEnumerable<TControl> controls = control.Controls.OfType<TControl>();
            if (filter != null)
            {
                controls = controls.Where(filter);
            }

            var subControls = from Control ctrl in control.Controls
                              from TControl subCtrl in GetNestedControls<TControl>(ctrl, filter)
                              select subCtrl;

            return controls.Union(subControls);
        }
    }
}
