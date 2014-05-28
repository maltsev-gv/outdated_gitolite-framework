using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;

namespace Resto.Framework.UI.Common
{
    public partial class CommonEditDialog : XtraForm
    {
        private ValidatedControl customControl = null;

        public CommonEditDialog()
        {
            InitializeComponent();
        }

        public ValidatedControl CustomControl
        {
            get
            {
                return customControl;
            }
            set
            {
                customControl = value;
                customControl.Callback = SetValidationInfo;

                var aW = customControl.Width + customControl.Margin.Left + customControl.Margin.Right;
                var aH =
                    customControl.Height + customControl.Margin.Top + customControl.Margin.Bottom +
                    panelControlButtons.Height;            
                ClientSize = new Size(aW, aH);

                panelControlMain.Controls.Add(customControl);

                customControl.Dock = DockStyle.Fill;


            }
        }

       public void SetValidationInfo()
       {
           simpleButtonOk.Enabled = customControl.Valid;
           textValidationInfo.Text = customControl.Info;
       }
    }
}