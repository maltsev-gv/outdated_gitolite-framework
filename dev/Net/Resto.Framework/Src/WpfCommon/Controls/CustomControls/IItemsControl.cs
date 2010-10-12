using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Resto.Framework.WpfCommon.Controls.CustomControls
{
    public interface IItemsControl
    {
        Panel ItemsHostPanel { get; set; }
        IItemContainerGenerator ItemContainerGenerator { get; }
    }
}
