using System.Windows.Forms;

namespace Resto.Framework.Common
{
    internal class GuiUtilInternal : IGuiUtil
    {
        #region Methods

        public void ShowErrorMessage(IWin32Window owner, string text, string caption)
        {
            GuiUtil.ShowErrorMessage(owner, text, caption);
        }

        public void ShowErrorMessage(IWin32Window owner, string text)
        {
            GuiUtil.ShowErrorMessage(owner, text);
        }

        public DialogResult ShowYesNoMessageBox(IWin32Window owner, string message)
        {
            return GuiUtil.ShowYesNoMessageBox(owner, message);
        }

        public DialogResult ShowMessageBox(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defButton)
        {
            return GuiUtil.ShowMessageBox(owner, text, caption, buttons, icon, defButton);
        }

        #endregion
    }
}