using DevExpress.XtraGrid.Columns;
using System.ComponentModel;

namespace Resto.Framework.UI.Common
{

    public class RestoGridColumn : GridColumn, IRestoGridClipboardColumn
    {
        /// <summary>
        /// Формат числового поля "Сумма; нулевые значения как пустая строка".
        /// </summary>
        public const string FormatSum_ZeroAsBlank = "#,##0.00;-#,##0.00;\"\"";

        /// <summary>
        /// Формат числового поля "Сумма; нулевые значения как прочерк"
        /// </summary>
        public const string FormatSum_ZeroAsDash = "#,##0.00;-#,##0.00;-";

        /// <summary>
        /// Формат числового поля "Сумма; нулевые значения как пустая строка".
        /// </summary>
        public const string FormatAmount_ZeroAsBlank = "0.000;-0.000;\"\"";

        /// <summary>
        /// Формат числового поля "Сумма; нулевые значения как прочерк"
        /// </summary>
        public const string FormatAmount_ZeroAsDash = "0.000;-0.000;-";

        private bool allowCopy = true;
        private bool allowPaste = true;
        private bool addToFieldChooser = true;

        [Category("Resto properties")]
        public string BoundedDataId { get; set; }

        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool AllowCopy
        {
            get
            {
                return allowCopy;
            }
            set
            {
                allowCopy = value;
            }
        }

        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool AllowPaste
        {
            get
            {
                return allowPaste;
            }
            set
            {
                allowPaste = value;
            }
        }

        /// <summary>
        /// Нужно ли добавлять столбец в FieldChooser
        /// </summary>
        [DefaultValue(true)]
        [Category("Resto properties")]
        public bool AddToFieldChooser
        {
            get { return addToFieldChooser; }
            set { addToFieldChooser = value; }
        }

        public GridColumn Column
        {
            get
            {
                return this;
            }
        }

        // RMS-32141: При экспорте в Excel создаются копии Column'ов, поэтому проверка
        // e.Column == someColumn (или Equals(e.Column, someColumn))
        // в обработчиках событий CustomUnboundColumnData не срабатывает; 
        // колонки нужно сравнивать по FieldName (или по ColumnName)
        public static bool AreSame(GridColumn col1, GridColumn col2)
        {
            if (col1 == null) return false;
            if (col2 == null) return false;

            return col1.FieldName.Equals(col2.FieldName);
        }
    }
}
