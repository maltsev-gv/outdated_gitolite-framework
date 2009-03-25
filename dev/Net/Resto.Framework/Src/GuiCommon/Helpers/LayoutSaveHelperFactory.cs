using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    public abstract class LayoutSaveHelperFactory
    {
        public abstract BaseLayoutSaveHelper CreateInstance(
            Control control
        );

        public abstract BaseLayoutSaveHelper CreateInstance(
            Control control, 
            DefaultLayoutCallback layoutCallback,
            string uniqueLayoutName
        );

        public abstract BaseLayoutSaveHelper CreateInstance(
            Control control,
            DefaultLayoutCallback layoutCallback,
            bool restore,
            string uniqueLayoutName
        );

    }

}