using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.ViewInfo;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Кнопка в стиле Office2003 без границы.
    /// </summary>
    public class BorderlessSimpleButton : SimpleButton
    {
        #region classes
        internal class BorderlessSimpleButtonViewInfo : SimpleButtonViewInfo
        {
            public BorderlessSimpleButtonViewInfo(BorderlessSimpleButton owner)
                : base(owner)
            {
            }

            protected override EditorButtonPainter GetButtonPainter()
            {
                return new EditorButtonPainter(new Office2003BorderlessSimpleButtonObjectPainter());
            }
        }

        internal class Office2003BorderlessSimpleButtonObjectPainter : Office2003ButtonInBarsObjectPainter
        {
            protected override void DrawNormal(ObjectInfoArgs e, AppearanceObject style)
            {
                var r = e.Bounds;
                var ee = e as StyleObjectInfoArgs;
                DrawNormalBorder(ee);
                e.Cache.Paint.FillRectangle(e.Graphics, GetNormalBackBrush(e), r);
            }
        }
        #endregion

        protected override BaseStyleControlViewInfo CreateViewInfo()
        {
            return new BorderlessSimpleButtonViewInfo(this);
        }
    }

}