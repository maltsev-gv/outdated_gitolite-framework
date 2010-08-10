using System;
using DevExpress.XtraEditors;
using Resto.Framework.UI.Common;

namespace Resto.UI
{
#warning //TODO: Разобраться с этим
    /// <summary>
    /// Класс наследник для быстрой реализации требуемого поведения (для выпуска 1.2).
    /// </summary>
    public class RestoDropDownButton : DropDownButton, IChangeable
    {
        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (Changed != null)
            {
                Changed(this, EventArgs.Empty);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            bool isOpened = IsOpened;
            base.OnClick(e);

            // Если базовый клик не изменил состояние попапа
            if (isOpened == IsOpened)
            {
                if (isOpened)
                {
                    HideDropDown();
                }
                else
                {
                    ShowDropDown();
                }
            }
        }

        #region IChangeable Members

        public event EventHandler Changed;

        #endregion IChangeable Members
    }
}
