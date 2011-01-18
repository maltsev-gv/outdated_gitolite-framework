using System.Windows.Forms;
using Resto.Framework.Properties;
namespace Resto.Framework.UI.Common
{
    public class DefaultMenuItemsFactory
    {
        public virtual ToolStripMenuItem CreateCopyItem()
        {
            return new ToolStripMenuItem(Resources.Copy);
        }

        public virtual ToolStripMenuItem CreateCutItem()
        {
            return new ToolStripMenuItem(Resources.Cut);
        }

        public virtual ToolStripMenuItem CreatePasteItem()
        {
            return new ToolStripMenuItem(Resources.Paste);
        }

        public virtual ToolStripMenuItem CreateAddItem()
        {
            return new ToolStripMenuItem(Resources.Add);
        }

        public virtual ToolStripMenuItem CreateEditItem()
        {
            return new ToolStripMenuItem(Resources.Edit);
        }

        public virtual ToolStripMenuItem CreateDeleteItem()
        {
            return new ToolStripMenuItem(Resources.Delete);
        }
    }
}