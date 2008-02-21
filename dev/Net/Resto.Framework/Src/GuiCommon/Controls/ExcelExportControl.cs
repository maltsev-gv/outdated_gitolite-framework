using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraTreeList;
using Resto.Framework.Common;
using Resto.Framework.UI.Common.ExcelExport;

namespace Resto.Framework.UI.Common
{
    public delegate void ExcelExportCallback(string filename);

    public delegate void BeforeExport();
    public delegate void AfterExport();

    public partial class ExcelExportControl : XtraUserControl
    {
        private GridControl _grid;
        private TreeList _list;

        private IPrintable dataSource;

        private readonly PrintingSystem ps = new PrintingSystem();
        private PrintableComponentLink link;
        private string _header = "";
        public event CreateAreaEventHandler Link_CreateDetailArea;
        public event CreateAreaEventHandler Link_CreateDetailFooterArea;
        public event CreateAreaEventHandler Link_CreateDetailHeaderArea;
        public event CreateAreaEventHandler Link_CreateInnerPageFooterArea;
        public event CreateAreaEventHandler Link_CreateInnerPageHeaderArea;
        public event CreateAreaEventHandler Link_CreateReportFooterArea;
        public event CreateAreaEventHandler Link_CreateReportHeaderArea;
        public event BeforeExport BeforeExport;
        public event AfterExport AfterExport;

        public ExcelExportControl()
        {
            InitializeComponent();
            Load += ExcelExportControl_Load;
        }

        void ExcelExportControl_Load(object sender, EventArgs e)
        {
            Button.Enabled = true;
        }

        public string Caption
        {
            get { return Button.Text; }
            set { Button.Text = value; }
        }


        [Obsolete("Use ExcelExportControl(IPrintable dataSource, string header) constructor")]
        public ExcelExportControl(GridControl grid, string header)
            : this()
        {
            Grid = grid;
            Header = header;
        }

        [Obsolete("Use ExcelExportControl(IPrintable dataSource, string header) constructor")]
        public ExcelExportControl(TreeList list, string header)
            : this()
        {
            List = list;
            Header = header;
        }

        public ExcelExportControl(IPrintable dataSource, string header)
        {
            DataSource = dataSource;
            Header = header;
        }

        #region events

        private void link_CreateReportFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateReportFooterArea != null)
                Link_CreateReportFooterArea(sender, e);
        }

        private void link_CreateInnerPageHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateInnerPageHeaderArea != null)
                Link_CreateInnerPageHeaderArea(sender, e);
        }

        private void link_CreateInnerPageFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateInnerPageFooterArea != null)
                Link_CreateInnerPageFooterArea(sender, e);
        }

        private void link_CreateDetailHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateDetailHeaderArea != null)
                Link_CreateDetailHeaderArea(sender, e);
        }

        private void link_CreateDetailFooterArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateDetailFooterArea != null)
                Link_CreateDetailFooterArea(sender, e);
        }

        private void link_CreateDetailArea(object sender, CreateAreaEventArgs e)
        {
            if (Link_CreateDetailArea != null)
                Link_CreateDetailArea(sender, e);
        }

        #endregion

        private void InitPrintableLink(IPrintable printable)
        {
            link = new PrintableComponentLink(ps);
            link.Component = printable;
            link.CreateReportHeaderArea += link_CreateReportHeaderArea;
            link.CreateDetailArea += link_CreateDetailArea;
            link.CreateDetailFooterArea += link_CreateDetailFooterArea;
            link.CreateDetailHeaderArea += link_CreateDetailHeaderArea;
            link.CreateInnerPageFooterArea += link_CreateInnerPageFooterArea;
            link.CreateInnerPageHeaderArea += link_CreateInnerPageHeaderArea;
            link.CreateReportFooterArea += link_CreateReportFooterArea;
            link.Margins = new Margins(10, 10, 10, 10);
            link.Landscape = true;            
        }

        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("Use ExcelExportControl.DataSource property")]
        public TreeList List
        {
            get { return _list; }
            set
            {
                _list = value;
                //InitPrintableLink(_list);
            }
        }

        [DefaultValue(null)]
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Obsolete("Use ExcelExportControl.DataSource property")]
        public GridControl Grid
        {
            get { return _grid; }
            set
            {
                _grid = value;
                //InitPrintableLink(Grid);
            }
        }

        [DefaultValue(null)]
        public IPrintable DataSource
        {
            get { return dataSource; }
            set
            {
                dataSource = value;
                InitPrintableLink(dataSource);
            }
        }

        public string Header
        {
            get { return _header; }
            set { _header = value; }
        }

        private void link_CreateReportHeaderArea(object sender, CreateAreaEventArgs e)
        {
            if (!String.IsNullOrEmpty(Header))
            {
                e.Graph.StringFormat = new BrickStringFormat(StringAlignment.Near);
                e.Graph.Font = new Font("Tahoma", 14, FontStyle.Bold);
                RectangleF rec = new RectangleF(0, 0, e.Graph.ClientPageSize.Width, 30);
                e.Graph.DrawString(Header, Color.Black, rec, BorderSide.None);
            }
            else if (Link_CreateReportHeaderArea != null)
                Link_CreateReportHeaderArea(sender, e);
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Export();
            //            EForm.Close();
        }

        private static bool CtrlShiftPressed()
        {
            return
                ((ModifierKeys & Keys.Shift) == Keys.Shift) &&
                ((ModifierKeys & Keys.Control) == Keys.Control);
        }

        public static string NormalizeFileName(string fileName)
        {
            foreach (char badChar in Path.GetInvalidFileNameChars())
            {
                int ind = fileName.IndexOf(badChar);
                if (ind >= 0)
                    fileName = fileName.Replace(badChar, ' ');
            }
            return fileName;
        }

        public void Export()
        {
            if (BeforeExport != null)
                BeforeExport();

            string fileName;
            try
            {
                fileName = TabManager.INSTANCE.GetTabCaption(TabManager.INSTANCE.GetCurrentTabId()) + ".xls";
            }
            catch
            {
                fileName = GuidGenerator.Next() + ".xls";
            }
            string path = Path.GetTempPath() + NormalizeFileName(fileName);

            // *** пока старые свойства присутсвуют - их нужно учитывать
            #warning Убрать после удаления obsolete свойств
            if (DataSource == null)
            {
                DataSource = _list;
            }
            if (dataSource == null)
            {
                DataSource = _grid;
            }
            if (dataSource == null)
            {
                throw new RestoException("ExcelExportControl.DataSource property must be defined.");
            }
            // ***

            GridView view;
            if ((link.Component is GridControl)||(link.Component.GetType().IsSubclassOf(typeof(GridControl))))
                view = ((GridControl)link.Component).DefaultView as GridView;
            else
                view = link.Component as GridView;

            if ((view != null) && (!CtrlShiftPressed()))
            {
                ExcelExportHelper.ExportToExcel(
                    view,
                    view.GridControl.DataSource as IList,
                    path,
                    Header,
                    ExportModes.Default,
                    true,
                    MainFormInstance.MainForm);
            }
            else
            {
                link.CreateDocument();
                XlsExportOptions options = new XlsExportOptions();
                options.UseNativeFormat = true;
                link.PrintingSystem.ExportToXls(@path, options);
                Process process = new Process();
                process.StartInfo.FileName = path;
                try
                {
                    process.Start();
                }
                catch
                {
                    GuiUtil.ShowMessageBox(this, "Произошла ошибка при попытке открыть файл \"" + path + "\" в Excel.",
                                           "Ошибка", new DialogResult[] {DialogResult.OK}, null, 0, MessageBoxIcon.None);
                }
            }

            if (AfterExport != null)
                AfterExport();
        }

        public SimpleButton ExportButton
        {
            get { return Button; }
        }
    }
}