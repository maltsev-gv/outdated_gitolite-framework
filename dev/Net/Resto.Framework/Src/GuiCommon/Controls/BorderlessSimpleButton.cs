using System.Drawing;
using System.Drawing.Drawing2D;

using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Кнопка в стиле Office2003 без границы.
    /// </summary>
    public class BorderlessSimpleButton : SimpleButton
    {
        #region classes
        internal class BorderlessSimpleButtonViewInfo : DevExpress.XtraEditors.ViewInfo.SimpleButtonViewInfo
        {
            public BorderlessSimpleButtonViewInfo(BorderlessSimpleButton owner)
                : base(owner)
            {
            }

            protected override DevExpress.XtraEditors.Drawing.EditorButtonPainter GetButtonPainter()
            {
                return new DevExpress.XtraEditors.Drawing.EditorButtonPainter(new Office2003BorderlessSimpleButtonObjectPainter());
            }
        }

        internal class Office2003BorderlessSimpleButtonObjectPainter : Office2003ButtonInBarsObjectPainter
        {
            protected override void DrawNormal(ObjectInfoArgs e, DevExpress.Utils.AppearanceObject style)
            {
                System.Drawing.Rectangle r = e.Bounds;
                StyleObjectInfoArgs ee = e as StyleObjectInfoArgs;
                DrawNormalBorder(ee);
                e.Cache.Paint.FillRectangle(e.Graphics, GetNormalBackBrush(e), r);
            }
        }
        #endregion

        protected override DevExpress.XtraEditors.ViewInfo.BaseStyleControlViewInfo CreateViewInfo()
        {
            return new BorderlessSimpleButtonViewInfo(this);
        }
    }

}