using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    public class RestoDataGridView : DataGridView
    {
        public RestoDataGridView()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        }
    }
}
