using System.Windows.Forms;

namespace Resto.Framework.Common
{
    internal class GuiUtilInternal : IGuiUtil
    {
        #region Methods

        public void ShowErrorMessage(Control owner, string text, string caption)
        {
            GuiUtil.ShowErrorMessage(owner, text, caption);
        }

        public void ShowErrorMessage(Control owner, string text)
        {
            GuiUtil.ShowErrorMessage(owner, text);
        }

        public DialogResult ShowYesNoMessageBox(Control owner, string message)
        {
            return GuiUtil.ShowYesNoMessageBox(owner, message);
        }

        public DialogResult ShowMessageBox(Control owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defButton)
        {
            return GuiUtil.ShowMessageBox(owner, text, caption, buttons, icon, defButton);
        }

        #endregion
    }
}