using System;
using DevExpress.XtraEditors;
using Resto.Framework.UI.Common;

namespace Resto.Framework.UI.Common
{

    public class ValidatedControl : XtraUserControl, IValidator
    {
        #region Data Members

        protected string validInfo;
        protected Callback validCallback;

        #endregion

        #region Events

        /// <summary>
        /// Применить настройки. Вызывается при нажатии Next (или ОК)
        /// на форме мастера настройки.
        /// </summary>
        public virtual void ApplySettings()
        {
        }

        #endregion

        #region IValidator Members

        public string Info
        {
            get { return validInfo; }
        }

        public Callback Callback
        {
            set { validCallback = value; }
        }

        public virtual bool Valid
        {
            get { return false; }
        }

        #endregion
    }
}
