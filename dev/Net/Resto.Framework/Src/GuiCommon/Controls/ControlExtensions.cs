using System;
using System.Collections.Generic;
using System.Reactive.Disposables;
using System.Windows.Forms;
using JetBrains.Annotations;
using Resto.Framework.UI.Common;

namespace Resto.Framework.GuiCommon.Controls
{
    public static class ControlExtensions
    {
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
    }
}
