using System.Drawing;
using System.Windows.Forms;

namespace Resto.Framework.UI.Common
{
    public partial class CommonEditDialog : DevExpress.XtraEditors.XtraForm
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
                return this.customControl;
            }
            set
            {
                this.customControl = value;
                this.customControl.Callback = SetValidationInfo;

                var aW = this.customControl.Width + this.customControl.Margin.Left + this.customControl.Margin.Right;
                var aH =
                    this.customControl.Height + this.customControl.Margin.Top + this.customControl.Margin.Bottom +
                    this.panelControlButtons.Height;            
                this.ClientSize = new Size(aW, aH);

                this.panelControlMain.Controls.Add(this.customControl);

                this.customControl.Dock = DockStyle.Fill;


            }
        }

       public void SetValidationInfo()
       {
           this.simpleButtonOk.Enabled = this.customControl.Valid;
           this.textValidationInfo.Text = this.customControl.Info;
       }
    }
}