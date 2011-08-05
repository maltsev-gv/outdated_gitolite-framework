using System;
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
    }
}
