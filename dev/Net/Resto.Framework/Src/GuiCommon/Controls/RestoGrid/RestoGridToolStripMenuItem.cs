using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    public class RestoGridToolStripMenuItem : ToolStripMenuItem
    {
        public ActionType ActionType { get; set; }

        public RestoGridToolStripMenuItem(string text, ActionType actionType) : base(text)
        {
            ActionType = actionType;
        }
    }
}