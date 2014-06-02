using System;
using DevExpress.XtraEditors;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Диалог для редактирования строки текста.
    /// </summary>
    public partial class StringEditDialog : XtraForm
    {
        #region Constructor
        protected StringEditDialog()
        {
            InitializeComponent();

            AutoSelectUserString = true;
        }
        public StringEditDialog(string header, string message, string userString)
            : this()
        {
            Header = header;
            Message = message;
            UserString = userString;
        }
        #endregion

        #region Properties
        /// <summary>
        /// Заголовок окна.
        /// </summary>
        public string Header
        {
            get { return Text; }
            set { Text = value; }
        }
        /// <summary>
        /// Сообщение для описания.
        /// </summary>
        public string Message
        {
            get { return labelMessage.Text; }
            set { labelMessage.Text = value; }
        }
        /// <summary>
        /// Редактируемая строка.
        /// </summary>
        public string UserString
        {
            get { return textUserString.Text; }
            set { textUserString.Text = value; }
        }
        /// <summary>
        /// Признак для автоматического выбора строки в редакторе.
        /// </summary>
        public bool AutoSelectUserString { get; set; }
        #endregion

        #region Event Handlers
        private void RestoStringEditDialog_Load(object sender, EventArgs e)
        {
            if (AutoSelectUserString)
                textUserString.SelectAll();
            textUserString.Focus();
        }
        #endregion
    }
}