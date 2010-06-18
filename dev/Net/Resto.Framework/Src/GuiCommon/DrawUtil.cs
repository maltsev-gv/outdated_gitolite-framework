using System.Drawing;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;

namespace Resto.Framework.Common
{
    public static class DrawUtil
    {
        public static Image DrawCheckBox(Size size, object value)
        {
            return DrawCheckBox(size, value, CheckStyles.Standard);
        }

        public static Image DrawCheckBox(Size size, object value, CheckStyles style)
        {
            Image image = new Bitmap(size.Width, size.Height);
            Graphics graphics = Graphics.FromImage(image);
            DrawCheckBox(size, value, style, graphics);
            return image;
        }

        public static void DrawCheckBox(Size size, object value, CheckStyles style, Graphics graphics)
        {
            RepositoryItemCheckEdit edit = new RepositoryItemCheckEdit { CheckStyle = style };
            CheckEditViewInfo info = (CheckEditViewInfo)edit.CreateViewInfo();
            CheckEditPainter painter = (CheckEditPainter)edit.CreatePainter();
            info.LookAndFeel = DevExpress.LookAndFeel.UserLookAndFeel.Default;
            info.EditValue = value;
            info.Bounds = new Rectangle(0, 0, size.Width, size.Height);
            info.CalcViewInfo(graphics);
            ControlGraphicsInfoArgs args = new ControlGraphicsInfoArgs(info, new DevExpress.Utils.Drawing.GraphicsCache(graphics), info.Bounds);
            painter.Draw(args);
            args.Cache.Dispose();
        }
    }
}