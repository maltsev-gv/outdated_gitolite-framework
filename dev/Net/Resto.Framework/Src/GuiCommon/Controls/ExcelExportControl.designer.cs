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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExcelExportControl));
            this.Button = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // Button
            // 
            resources.ApplyResources(this.Button, "Button");
            this.Button.Image = global::Resto.Framework.Properties.Resources.Excel;
            this.Button.Name = "Button";
            // 
            // ExcelExportControl
            // 
            this.Controls.Add(this.Button);
            this.Name = "ExcelExportControl";
            resources.ApplyResources(this, "$this");
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton Button;
    }
}
