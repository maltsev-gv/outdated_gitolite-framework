namespace Resto.Framework.UI.Common.Tree
{
    partial class RestoTreeList
    {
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
            this.imageList = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // imageList
            // 
            this.imageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // RestoTreeList
            // 
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.RestoTreeList_MouseDown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.RestoTreeList_KeyDown);
            this.GetStateImage += new DevExpress.XtraTreeList.GetStateImageEventHandler(this.RestoTreeList_GetStateImage);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.ImageList imageList;
        private System.ComponentModel.IContainer components;
    }
}
