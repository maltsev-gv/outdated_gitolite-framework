using DevExpress.XtraGrid.Columns;
namespace Resto.Framework.UI.Common
{
    public interface IRestoGridClipboardColumn
    {
        /// <summary>
        /// Имя свойства отображаемого в колонке
        /// </summary>
        string FieldName { get; set; }
        /// <summary>
        /// Идентификатор колонки
        /// </summary>
        string BoundedDataId { get; set; }
        /// <summary>
        /// Свойство показывающее возможность копирования данных из колонки
        /// </summary>
        bool AllowCopy { get; set; }
        /// <summary>
        /// Свойство показывающее возможность вставки данных в колонку
        /// </summary>
        bool AllowPaste { get; set; }
        /// <summary>
        /// Ссылка на колонку
        /// </summary>
        GridColumn Column { get; }
    }
}