using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.ViewInfo;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Кнопка с поддержкой смены картинки в "горячем" и нажатом виде.
    /// </summary>
    public class HotImageSimpleButton : SimpleButton
    {
        #region classes
        internal class HotImageSimpleButtonViewInfo : SimpleButtonViewInfo
        {
            public HotImageSimpleButtonViewInfo(HotImageSimpleButton owner)
                : base(owner)
            {
            }

            protected override DevExpress.XtraEditors.Drawing.EditorButtonPainter GetButtonPainter()
            {
                return new DevExpress.XtraEditors.Drawing.EditorButtonPainter(new Office2003HotImageSimpleButtonObjectPainter());
            }
        }

        internal class Office2003HotImageSimpleButtonObjectPainter : Office2003ButtonInBarsObjectPainter
        {
            protected override Brush GetHotBackBrush(ObjectInfoArgs e, bool pressed)
            {
                Color c1, c2;
                c1 = pressed ? Office2003Colors.Default[Office2003Color.Button1Pressed] : Office2003Colors.Default[Office2003Color.Button1Hot];
                c2 = pressed ? Office2003Colors.Default[Office2003Color.Button2Pressed] : Office2003Colors.Default[Office2003Color.Button2Hot];
                AppearanceObject obj = GetStyle(e);
                if (obj.GetBackColor() != Color.Empty && obj.GetBackColor2() != Color.Empty)
                {
                    c1 = obj.GetBackColor2();
                    c2 = obj.GetBackColor();
                    if (pressed && c1 != Color.Transparent)
                    {
                        c1 = ControlPaint.Dark(c1);
                    }
                }
                return e.Cache.GetGradientBrush(e.Bounds, c1, c2, LinearGradientMode.Vertical);
            }
        }

        #endregion

        private Boolean hotMode = false;
        private Boolean pressedMode = false;
        private Image normalImage;

        [Description("Gets or sets the button hot image."), Category(CategoryName.Appearance), DefaultValue(null)]
        [Localizable(true)]
        public Image HotImage { get; set; }

        [Description("Gets or sets the button pressed image."), Category(CategoryName.Appearance), DefaultValue(null)]
        [Localizable(true)]
        public Image PressedImage { get; set; }

        protected override DevExpress.XtraEditors.ViewInfo.BaseStyleControlViewInfo CreateViewInfo()
        {
            return new HotImageSimpleButtonViewInfo(this);
        }

        protected override void OnMouseEnter(System.EventArgs e)
        {
            if (HotImage != null)
            {
                hotMode = true;
                if (!pressedMode)
                    normalImage = Image;
                Image = HotImage;
            }
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            if (hotMode)
            {
                hotMode = false;
                if (pressedMode)
                    Image = PressedImage;
                else
                    Image = normalImage;
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (PressedImage != null)
            {
                pressedMode = true;
                if (!hotMode)
                    normalImage = Image;
                Image = PressedImage;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (pressedMode)
            {
                pressedMode = false;
                if (hotMode)
                    Image = HotImage;
                else
                    Image = normalImage;
            }
            base.OnMouseUp(e);
        }
    }

}
