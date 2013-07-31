using DevExpress.XtraEditors;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    partial class DropDownListSelector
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
            this.components = new System.ComponentModel.Container();
            this.Button = new DevExpress.XtraEditors.SimpleButton();
            this.Menu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.SuspendLayout();
            // 
            // Button
            // 
            this.Button.Appearance.Options.UseTextOptions = true;
            this.Button.Appearance.TextOptions.Trimming = DevExpress.Utils.Trimming.EllipsisCharacter;
            this.Button.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.NoWrap;
            this.Button.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Button.Image = global::Resto.Framework.Properties.Resources.Down;
            this.Button.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight;
            this.Button.Location = new System.Drawing.Point(0, 0);
            this.Button.Name = "Button";
            this.Button.Size = new System.Drawing.Size(130, 36);
            this.Button.TabIndex = 0;
            this.Button.Text = CurrencyResources.Select;
            this.Button.Click += new System.EventHandler(this.Button_Click);
            // 
            // Menu
            // 
            this.Menu.Name = "Menu";
            this.Menu.Size = new System.Drawing.Size(61, 4);
            // 
            // DropDownListSelector
            // 
            this.Controls.Add(this.Button);
            this.Name = "DropDownListSelector";
            this.Size = new System.Drawing.Size(130, 36);
            this.ResumeLayout(false);

        }

        #endregion

        public DevExpress.XtraEditors.SimpleButton Button;
        private System.Windows.Forms.ContextMenuStrip Menu;
    }
}
