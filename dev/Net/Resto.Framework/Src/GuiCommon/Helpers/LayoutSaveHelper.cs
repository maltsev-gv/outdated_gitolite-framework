using System.Windows.Forms;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public static class LayoutSaveHelperBuilder
    {
        private static LayoutSaveHelperFactory factory;

        public static LayoutSaveHelperFactory Factory
        {
            get
            {
                if (factory == null)
                    throw new RestoException("LayoutSaveHelperFactory is null");
                return factory;
            }
            set
            {
                factory = value;
            }
        }

        public static BaseLayoutSaveHelper  CreateLayoutSaveHelper(Control control)
        {
            return Factory.CreateInstance(control);
        }

        public static BaseLayoutSaveHelper  CreateLayoutSaveHelper(Control control, DefaultLayoutCallback layoutCallback)
        {
            return Factory.CreateInstance(control, layoutCallback);
        }

        public static BaseLayoutSaveHelper  CreateLayoutSaveHelper(Control control, DefaultLayoutCallback layoutCallback, bool restore)
        {
            return Factory.CreateInstance(control, layoutCallback, restore);
        }

    }
}