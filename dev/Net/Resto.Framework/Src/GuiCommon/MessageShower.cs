using System.Windows.Forms;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Реализует <see cref="IMessageShower"/>.
    /// </summary>
    public class MessageShower : IMessageShower
    {
        private readonly IWin32Window handle;

        /// <summary>
        /// Инициализирует новый экземпляр класса <see cref="MessageShower"/>.
        /// </summary>
        /// <param name="handle">Интерфейс с хэндлом окна для вывода сообщения в потоке, в котором это окно было создано.</param>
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
