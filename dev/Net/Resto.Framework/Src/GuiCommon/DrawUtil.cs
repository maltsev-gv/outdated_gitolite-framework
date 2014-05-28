using System.Drawing;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.ViewInfo;

namespace Resto.Framework.Common
{
    public static class DrawUtil
    {
        public static Image DrawCheckBox(Size size, bool? value)
        {
            return DrawCheckBox(size, value, CheckStyles.Standard);
        }

        public static Image DrawCheckBox(Size size, bool? value, CheckStyles style)
        {
            Image image = new Bitmap(size.Width, size.Height);
            var graphics = Graphics.FromImage(image);
            DrawCheckBox(size, value, style, graphics);
            return image;
        }

        public static void DrawCheckBox(Size size, bool? value, CheckStyles style, Graphics graphics)
        {
            var edit = new RepositoryItemCheckEdit { CheckStyle = style };
            var info = (CheckEditViewInfo)edit.CreateViewInfo();
            var painter = (CheckEditPainter)edit.CreatePainter();
            info.LookAndFeel = UserLookAndFeel.Default;
            info.EditValue = value;
            info.Bounds = new Rectangle(0, 0, size.Width, size.Height);
            info.CalcViewInfo(graphics);
            var args = new ControlGraphicsInfoArgs(info, new GraphicsCache(graphics), info.Bounds);
            painter.Draw(args);
            args.Cache.Dispose();
        }
    }
}