using System.Windows.Forms;

namespace Resto.Framework.Common
{
    public interface IGuiUtil
    {
        #region Methods

        void ShowErrorMessage(IWin32Window owner, string text, string caption);

        void ShowErrorMessage(IWin32Window owner, string text);

        DialogResult ShowYesNoMessageBox(IWin32Window owner, string message);

        DialogResult ShowMessageBox(IWin32Window owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defButton);

        #endregion
    }
}