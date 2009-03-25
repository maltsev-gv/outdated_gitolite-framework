using System.Windows.Forms;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public static class LayoutSaveHelperBuilder
    {
        public static LayoutSaveHelperFactory Factory { get; set; }

        private static void CheckFactory()
        {
            if (Factory == null)
                throw new RestoException("LayoutSaveHelperFactory is null");        
        }

        public static BaseLayoutSaveHelper  CreateLayoutSaveHelper(Control control)
        {
            CheckFactory();
            return Factory.CreateInstance(control);
        }

        public static BaseLayoutSaveHelper CreateLayoutSaveHelper(Control control, DefaultLayoutCallback layoutCallback, string uniqueLayoutName)
        {
            CheckFactory();
            return Factory.CreateInstance(control, layoutCallback, uniqueLayoutName);
        }

        public static BaseLayoutSaveHelper CreateLayoutSaveHelper(Control control, DefaultLayoutCallback layoutCallback, bool restore, string uniqueLayoutName)
        {
            CheckFactory();
            return Factory.CreateInstance(control, layoutCallback, restore, uniqueLayoutName);
        }

    }
}