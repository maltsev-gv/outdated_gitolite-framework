using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public delegate bool CloseTabHandler(UserControl control);
    public delegate void FocusTabHandler(UserControl control, bool closingTab);
    public delegate void VisibilityUpdated();

    public static class TabManager
    {
        private static BaseTabManager instance;

        private static TabManagerAbstractFactory tabManagerFactory;
        public static TabManagerAbstractFactory TabManagerFactory
        {
            get
            {
                if (tabManagerFactory == null)
                    throw new RestoException("TabManagerFactory is null");
                return tabManagerFactory;
            }
            set
            {
                tabManagerFactory = value;
            }
        }


        public static BaseTabManager INSTANCE
        {
            get
            {
                if (instance == null)
                {
                    throw new RestoException("TabManager INSTANCE is null");
                }
                return instance;
            }
        }

        /// <summary>
        /// Устанавливет  XtraTabControl с которым работает TabManager
        /// </summary>
        /// <param name="tabControl"></param>
        /// <param name="button"></param>
        public static void SetInstance(XtraTabControl tabControl, SimpleButton button)
        {
            if (tabControl == null)
            {
                throw new RestoException("tabControl is null");
            }
            instance = TabManagerFactory.CreateInstance(tabControl, button);
        }

    }
}