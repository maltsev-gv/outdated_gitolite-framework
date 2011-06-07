using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Интерфейс, описывающий формирование данных для копирования из грида.
    /// </summary>
    public interface IRestoClipboardDataFormer
    {
        /// <summary>
        /// Метод, осуществляющий формирования данных(класс FormClipboardData) 
        /// из грида
        /// </summary>
        /// <param name="operationType">Тип операции(копировать, вырезать, вставить)</param>
        /// <param name="clipboard"></param>
        /// <param name="gridView">Грид, который является источником для данных</param>
        /// <returns>Список строк, инкапстулированных в класс RestoClipboardData</returns>
        RestoClipboardData FormClipboardData(RestoClipboardOperationType operationType, RestoGridClipboard clipboard,
            GridView gridView);
    }
}
