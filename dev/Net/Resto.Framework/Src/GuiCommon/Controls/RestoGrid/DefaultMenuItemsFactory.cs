using System.Windows.Forms;
namespace Resto.Framework.UI.Common
{
    public class DefaultMenuItemsFactory
    {
        private const string CONTEXT_MENU_ADD_LABEL = "Добавить...";
        private const string CONTEXT_MENU_DELETE_LABEL = "Удалить...";
        private const string CONTEXT_MENU_EDIT_LABEL = "Редактировать...";
        private const string CONTEXT_MENU_CLIPBOARD_COPY = "Копировать";
        private const string CONTEXT_MENU_CLIPBOARD_PASTE = "Вставить";
        private const string CONTEXT_MENU_CLIPBOARD_CUT = "Вырезать";

        public virtual ToolStripMenuItem CreateCopyItem()
        {
            return new ToolStripMenuItem(CONTEXT_MENU_CLIPBOARD_COPY);
        }

        public virtual ToolStripMenuItem CreateCutItem()
        {
            return new ToolStripMenuItem(CONTEXT_MENU_CLIPBOARD_CUT);
        }

        public virtual ToolStripMenuItem CreatePasteItem()
        {
            return new ToolStripMenuItem(CONTEXT_MENU_CLIPBOARD_PASTE);
        }

        public virtual ToolStripMenuItem CreateAddItem()
        {
            return new ToolStripMenuItem(CONTEXT_MENU_ADD_LABEL);
        }

        public virtual ToolStripMenuItem CreateEditItem()
        {
            return new ToolStripMenuItem(CONTEXT_MENU_EDIT_LABEL);
        }

        public virtual ToolStripMenuItem CreateDeleteItem()
        {
            return new ToolStripMenuItem(CONTEXT_MENU_DELETE_LABEL);
        }
    }
}