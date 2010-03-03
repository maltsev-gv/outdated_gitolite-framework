using System.Windows.Forms;
using System.Drawing;
using DevExpress.XtraTab;
using DevExpress.XtraEditors;
using Resto.Framework.Common;
using DevExpress.Utils;

namespace Resto.Framework.UI.Common
{
    public sealed class RestoTabPage : XtraTabPage
    {
        private static readonly Font CAPTION_FONT = new Font("Tahoma", 16);

        private readonly GroupControl group;
        private readonly Control userControl;

        internal RestoTabPage(XtraTabControl parent, string id, string name, Control userControl)
        {
            if (userControl == null)
                throw new RestoException("User control must be defined");

            this.userControl = userControl;
            Tag = id;

            parent.TabPages.Insert(0, this);

            group = new GroupControl();
            group.Dock = DockStyle.Fill;
            group.AppearanceCaption.Font = CAPTION_FONT;
            group.AppearanceCaption.TextOptions.Trimming = Trimming.EllipsisWord;
            group.ShowCaption = true;
            Controls.Add(group);

            userControl.Dock = DockStyle.Fill;
            group.Controls.Add(userControl);
            Text = name;
            ShowCloseButton = DefaultBoolean.True;
        }

        public override string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                if (group != null)
                {
                    group.Text = value;// +" [" + group.Controls[0] + "]";
                }
            }
        }

        public Control UserControl
        {
            get { return userControl; }
        }
    }
}