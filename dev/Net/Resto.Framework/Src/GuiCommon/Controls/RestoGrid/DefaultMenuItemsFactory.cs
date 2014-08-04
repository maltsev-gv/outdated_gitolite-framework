using System.Windows.Forms;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    public class DefaultMenuItemsFactory
    {
        public virtual ToolStripMenuItem CreateCopyItem()
        {
            return new RestoGridToolStripMenuItem(Resources.Copy, ActionType.COPY);
        }

        public virtual ToolStripMenuItem CreateCutItem()
        {
            return new RestoGridToolStripMenuItem(Resources.Cut, ActionType.CUT);
        }

        public virtual ToolStripMenuItem CreatePasteItem()
        {
            return new RestoGridToolStripMenuItem(Resources.Paste, ActionType.PASTE);
        }

        public virtual ToolStripMenuItem CreateAddItem()
        {
            return new RestoGridToolStripMenuItem(Resources.Add, ActionType.ADD);
        }

        public virtual ToolStripMenuItem CreateEditItem()
        {
            return new RestoGridToolStripMenuItem(Resources.Edit, ActionType.EDIT);
        }

        public virtual ToolStripMenuItem CreateDeleteItem()
        {
            return new RestoGridToolStripMenuItem(Resources.Delete, ActionType.REMOVE);
        }
    }
}