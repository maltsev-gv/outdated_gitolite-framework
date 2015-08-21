using System.Windows.Forms;

namespace Resto.Framework.Common
{
    public interface IGuiUtil
    {
        void ShowErrorMessage(Control owner, string text, string caption);

        void ShowErrorMessage(Control owner, string text);

        DialogResult ShowYesNoMessageBox(Control owner, string message);

        DialogResult ShowMessageBox(Control owner, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon,
            MessageBoxDefaultButton defButton);
    }
}