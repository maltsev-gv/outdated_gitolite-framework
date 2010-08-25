using System.Windows.Forms;
using Resto.Framework.Common;

namespace Resto.UI.PriceCategoriesManager
{
    /// <summary>
    /// Реализует <see cref="IMessageShower"/>.
    /// </summary>
    public class MessageShower : IMessageShower
    {
        private readonly IWin32Window handle;

        public MessageShower(IWin32Window handle)
        {
            this.handle = handle;
        }

        #region Implementation of IMessageShower

        /// <summary>
        /// Реализует <see cref="IMessageShower.IsConfirmed"/>.
        /// </summary>
        public bool IsConfirmed(string message)
        {
            return GuiUtil.ShowConfirmationDialog(handle, message, "Да") == DialogResult.Yes;
        }

        #endregion
    }
}
