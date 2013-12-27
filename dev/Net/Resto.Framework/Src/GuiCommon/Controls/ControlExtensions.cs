using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Windows.Forms;
using JetBrains.Annotations;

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
    }
}
