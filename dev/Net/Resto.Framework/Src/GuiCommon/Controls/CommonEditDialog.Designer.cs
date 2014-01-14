using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    partial class CommonEditDialog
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CommonEditDialog));
            this.panelControlMain = new DevExpress.XtraEditors.PanelControl();
            this.panelControlButtons = new DevExpress.XtraEditors.PanelControl();
            this.textValidationInfo = new DevExpress.XtraEditors.TextEdit();
            this.simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButtonOk = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.panelControlMain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControlButtons)).BeginInit();
            this.panelControlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textValidationInfo.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControlMain
            // 
            this.panelControlMain.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            resources.ApplyResources(this.panelControlMain, "panelControlMain");
            this.panelControlMain.Name = "panelControlMain";
            // 
            // panelControlButtons
            // 
            this.panelControlButtons.Appearance.BackColor = ((System.Drawing.Color)(resources.GetObject("panelControlButtons.Appearance.BackColor")));
            this.panelControlButtons.Appearance.Options.UseBackColor = true;
            this.panelControlButtons.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.panelControlButtons.Controls.Add(this.textValidationInfo);
            this.panelControlButtons.Controls.Add(this.simpleButtonCancel);
            this.panelControlButtons.Controls.Add(this.simpleButtonOk);
            resources.ApplyResources(this.panelControlButtons, "panelControlButtons");
            this.panelControlButtons.Name = "panelControlButtons";
            // 
            // textValidationInfo
            // 
            resources.ApplyResources(this.textValidationInfo, "textValidationInfo");
            this.textValidationInfo.Name = "textValidationInfo";
            this.textValidationInfo.Properties.Appearance.ForeColor = ((System.Drawing.Color)(resources.GetObject("textValidationInfo.Properties.Appearance.ForeColor")));
            this.textValidationInfo.Properties.Appearance.Options.UseForeColor = true;
            this.textValidationInfo.Properties.ReadOnly = true;
            // 
            // simpleButtonCancel
            // 
            resources.ApplyResources(this.simpleButtonCancel, "simpleButtonCancel");
            this.simpleButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.simpleButtonCancel.Name = "simpleButtonCancel";
            // 
            // simpleButtonOk
            // 
            resources.ApplyResources(this.simpleButtonOk, "simpleButtonOk");
            this.simpleButtonOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButtonOk.Name = "simpleButtonOk";
            // 
            // CommonEditDialog
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelControlMain);
            this.Controls.Add(this.panelControlButtons);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CommonEditDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            ((System.ComponentModel.ISupportInitialize)(this.panelControlMain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControlButtons)).EndInit();
            this.panelControlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textValidationInfo.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControlMain;
        private DevExpress.XtraEditors.SimpleButton simpleButtonOk;
        private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
        private DevExpress.XtraEditors.PanelControl panelControlButtons;
        private DevExpress.XtraEditors.TextEdit textValidationInfo;
    }
}