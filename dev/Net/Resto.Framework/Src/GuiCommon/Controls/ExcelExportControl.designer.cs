namespace Resto.Framework.UI.Common
{
    partial class ExcelExportControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Button = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // Button
            // 
            this.Button.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Button.Image = global::Resto.Framework.Properties.Resources.Excel;
            this.Button.Location = new System.Drawing.Point(0, 0);
            this.Button.Name = "Button";
            this.Button.Size = new System.Drawing.Size(98, 30);
            this.Button.TabIndex = 0;
            this.Button.Text = "Excel...";
            this.Button.Click += new System.EventHandler(this.Button_Click);
            // 
            // ExcelExportControl
            // 
            this.Controls.Add(this.Button);
            this.Name = "ExcelExportControl";
            this.Size = new System.Drawing.Size(98, 30);
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton Button;
    }
}
