using DevExpress.XtraEditors;
using DevExpress.XtraTab;

namespace Resto.Framework.UI.Common
{
    public abstract class TabManagerAbstractFactory
    {
        public abstract BaseTabManager CreateInstance(XtraTabControl tabControl, SimpleButton button);
    }
}