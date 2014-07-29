using System.Windows.Forms;
using Resto.Framework.Properties;

// ReSharper disable CheckNamespace
namespace Resto.Framework.UI.Common
// ReSharper restore CheckNamespace
{
    public class DefaultMenuItemsFactory
    {
        public virtual string CreateCopyItem()
        {
            return Resources.Copy;
        }

        public virtual string CreateCutItem()
        {
            return Resources.Cut;
        }

        public virtual string CreatePasteItem()
        {
            return Resources.Paste;
        }

        public virtual string CreateAddItem()
        {
            return Resources.Add;
        }

        public virtual string CreateEditItem()
        {
            return Resources.Edit;
        }

        public virtual string CreateDeleteItem()
        {
            return Resources.Delete;
        }
    }
}