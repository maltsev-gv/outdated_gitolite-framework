using System;
using System.Collections.Generic;

using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;

namespace Resto.Framework.UI.Common.ExcelExport
{
    /// <summary>
    /// Вспомогательный класс для оптимизации поиска родительской строки-группировки для строки данных.
    /// Стандартный поиск View.GetParentRowHandle(...) работает очень медленно на больших объемах, т.к.
    /// использует полный перебор нетипизированного списка.
    /// 
    /// Идея метода в следующем:
    /// 1) Целесообразно хранить только строки-группировки нижнего уровня, т.к. только у них могут быть 
    /// потомки строки данных
    /// 2) Поиск родительских строк обычно осуществляется в цикле, от верхней строки до нижней, т.о.
    /// оптимальной будет следующая стратегия поиска:
    ///  - Кэш формируется перед тяжелыми операциями с гридом и хранит в себе список строк-групировок 
    /// нижнего уровня в порядке следования
    ///  - последняя найденная (ПН) строка-группировка верхнего уровня запоминается
    ///  - для искомой строки данных проверяется, не является ли она потомком ПН
    ///  - если нет - поиск родительской строки осуществляется от ПН до конца списка
    ///  - если не найдено - от начала списка до ПН
    /// </summary>
    internal sealed class LastLevelGroupRowsInfoCache
    {
        // список всех строк-группировок нижнего уровня 
        private readonly List<GroupRowInfo> lastLevelGroupRows;

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="view">View для которого нужно построить кэш</param>
        public LastLevelGroupRowsInfoCache(BaseView view)
        {
            // запоминаем все строки-группировки нижнего уровня 
            GroupRowInfoCollection allGroups = view.DataController.GroupInfo;
            lastLevelGroupRows = new List<GroupRowInfo>(allGroups.Count);
            foreach (GroupRowInfo info in allGroups)
            {
                if (allGroups.IsLastLevel(info))
                {
                    lastLevelGroupRows.Add(info);
                }
            }
        }

        // последняя запрошенная группа
        private GroupRowInfo lastUsedGroup = null;
        // индекс последней запрошенной группы
        private int lastUsedGroupInd = -1;

        /// <summary>
        /// Найти родительскую группу в части списка
        /// </summary>
        /// <param name="dataRowHandle">Строка данных</param>
        /// <param name="startIndex">Начальный индекс диапазона строк для поиска</param>
        /// <param name="endIndex">Конечный индекс диапазона строк для поиска</param>
        /// <returns></returns>
        private int FindParentGroupInListFragment(int dataRowHandle, int startIndex, int endIndex)
        {
            for (int i = startIndex; i <= endIndex; i++ )
            {
                GroupRowInfo groupInfo = lastLevelGroupRows[i];
                if (groupInfo.ContainsControllerRow(dataRowHandle))
                {
                    lastUsedGroupInd = i;
                    lastUsedGroup = groupInfo;
                    return groupInfo.Handle;
                }
            }
            return XtraGridHelper.BAD_ROW_INDEX;
        }

        /// <summary>
        /// Поиск родительской строки-группировки для строки данных
        /// </summary>
        /// <param name="dataRowHandle">Строка данных</param>
        /// <returns>Строка-группировка (BAD_ROW_INDEX если не найдена)</returns>
        private int FindParentGroup(int dataRowHandle)
        {
            // ищем родителя в следующих группах
            if (FindParentGroupInListFragment(
                    dataRowHandle,
                    Math.Min(lastUsedGroupInd + 1, lastLevelGroupRows.Count - 1),
                    lastLevelGroupRows.Count - 1
                ) != XtraGridHelper.BAD_ROW_INDEX)
            {
                return lastUsedGroup.Handle;
            }

            // ищем родителя в предыдущих группах
            if (FindParentGroupInListFragment(
                    dataRowHandle,
                    0,
                    Math.Max(0, lastUsedGroupInd - 1)
                ) != XtraGridHelper.BAD_ROW_INDEX)
            {
                return lastUsedGroup.Handle;
            }

            return XtraGridHelper.BAD_ROW_INDEX;

        }

        /// <summary>
        /// Получить родительскую строку-группировку для строки данных
        /// </summary>
        /// <param name="dataRowHandle">Строка данных</param>
        /// <returns>Родительская строка-группировка</returns>
        public int GetParentRowHandle(int dataRowHandle)
        {
            // проверяем - не явлеятся ли последняя обработанная группировка родителем 
            // для данной строки данных?
            if ((lastUsedGroup != null) && 
                (lastUsedGroup.ContainsControllerRow(dataRowHandle)))
            {
                return lastUsedGroup.Handle;
            }
            // если не является - ищем
            return FindParentGroup(dataRowHandle);
        }
    }
}