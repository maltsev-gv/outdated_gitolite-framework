using System;
using System.Windows.Forms;
using JetBrains.Annotations;
using Wintellect;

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
            return new Disposer(control.ResumeLayout);
        }
    }
}
