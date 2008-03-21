using System;
using System.Collections.Generic;
//using System.Windows.Forms;

using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common.ExcelExport
{
    internal enum ExportMode { Simple, FlatPaging, GroupPaging };

    internal sealed class ExportPageDescriptorsBuilder
    {
        /// <summary>
        /// Максимально допустимое кол-во строк неа листе Excel
        /// </summary>
        private const int MAX_EXCEL_ROWS = 65000; // на самом деле ограничение 65536

        /// <summary>
        /// Сформировать список строк-группировок в соответствии с предыдущим описателем фрагмента
        /// </summary>
        /// <param name="prevDescriptor">Предыдущий описатетель</param>
        /// <param name="curDescriptor">Текущий описатель</param>
        private static void BuildHeaderRowsFromPrevDescriptor(ExportPageDescriptor prevDescriptor, 
            ExportPageDescriptor curDescriptor)
        {
            foreach (int rowInd in prevDescriptor.HeaderRows)
                curDescriptor.HeaderRows.Add(rowInd);
        }

        /// <summary>
        /// Определить индекс последней строки фрагмента (для режима группировки)
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="firstInd">Индекс начальной строки данных фрагмента</param>
        /// <param name="stopRowInd">Индекс конечной строки фрагмента</param>
        /// <returns>Индекс последней строки фрагмента</returns>
        /// <param name="groupRowsCache">Кэш строк-группировок нижнего уровня</param>
        private static int DefineLastIndex(GridView view, int firstInd,
            int stopRowInd, LastLevelGroupRowsInfoCache groupRowsCache)
        {
            // устанавливаем конечный индекс равным начальному
            int lastInd = firstInd;
            // запоминаем количество полей-группировок
            int groupCount = view.GroupedColumns.Count;
            // запоминаем родительскую группировку нижнего уровня
            int lastGroupRow = view.GetParentRowHandle(firstInd);
            // инициализируем счетчик обработанных строк
            // уже обработано Количество Группировок (установлено в дескрипторе) + 1 (первая строка)
            int processedRowsCount = groupCount + 1;
            // до тех пор, пока количество обработанных строк не превысит максимально допустимое и 
            // следующая строка не будет находится вне диапазона..
            while ((processedRowsCount < MAX_EXCEL_ROWS)
                   && (!XtraGridHelper.IsOutOfRangeRow(view, lastInd + 1))
                   && (lastInd <= stopRowInd))
            {
                // перемещаемся на следующую строку данных
                lastInd++;
                processedRowsCount++;
                // принадлежит ли она предыдущей группировке?
                int curGroupRow = groupRowsCache.GetParentRowHandle(lastInd);
                if (curGroupRow != lastGroupRow)
                {
                    // если нет - запоминаем группировку
                    lastGroupRow = curGroupRow;
                    // и увеличиваем счетчик обработанных строк на кол-во группировок
                    processedRowsCount = processedRowsCount + groupCount;
                }
            }
            return lastInd;
        }

        /// <summary>
        /// Построение списка дескрипторов для обычного режима экспорта (мало строк)
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="exportParams">Параметры экспорта</param>
        /// <param name="descriptors">Список дескрипторов</param>
        /// <param name="curIndex">Индекс строки с которой начинается экспорт</param>
        /// <param name="rowsToExport">Количество строк, которые нужно экспортировать</param>
        private static void BuildDescriptorsForSimpleMode(GridView view, ExportParams exportParams, 
            ICollection<ExportPageDescriptor> descriptors, int curIndex, int rowsToExport)
        {
            ExportPageDescriptor descr = new ExportPageDescriptor();
            if ((exportParams.Modes & ExportModes.SelectedOnly) == ExportModes.SelectedOnly)
            {
                int firstRow = curIndex;
                int endRow = curIndex;
                XtraGridHelper.GetDataRowBoundsForGroupMode(view, ref firstRow, ref endRow);
                descr.FirstRow = firstRow;
                descr.EndRow = endRow;
            }
            else
            {
                descr.FirstRow = curIndex;
                descr.EndRow = rowsToExport - 1;
            }
            descriptors.Add(descr);

        }

        /// <summary>
        /// Построение списка дескрипторов для режима FlatPaging (разбиение плоского грида на страницы)
        /// </summary>
        /// <param name="descriptors">Список дескрипторов</param>
        /// <param name="curIndex">Индекс, с которого нужно начать разбиение</param>
        /// <param name="viewRowCount">Количество строк грида</param>
        private static void BuildDescriptorsForFlatPagingMode(
            ICollection<ExportPageDescriptor> descriptors, int curIndex, int viewRowCount)
        {
            // разбиваем строки на страницы, равные максимально допустимому количеству
            while (curIndex < viewRowCount)
            {
                ExportPageDescriptor descr =
                    new ExportPageDescriptor
                        {
                            FirstRow = curIndex,
                            EndRow = Math.Min(curIndex + MAX_EXCEL_ROWS, viewRowCount - 1)
                        };
                curIndex = descr.EndRow + 1;
                descriptors.Add(descr);
            }
        }

        /// <summary>
        /// Построение списка дескрипторов для режима GroupPaging (разбиение грида с группировкой на страницы)
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="exportParams">Параметры экспорта</param>
        /// <param name="descriptors">Список дескрипторов</param>
        /// <param name="curIndex">Индекс с которого нужно начать разбиение</param>
        private static void BuildDescriptorsForGroupPagingMode(GridView view, ExportParams exportParams, 
            IList<ExportPageDescriptor> descriptors, int curIndex)
        {
            int groupCount = view.GroupedColumns.Count;

            int lastIndex = curIndex;
            if ((exportParams.Modes & ExportModes.SelectedOnly) == ExportModes.SelectedOnly)
            {
                curIndex = XtraGridHelper.GetGroupRow(view, curIndex);
                XtraGridHelper.GetDataRowBoundsForGroupMode(view, ref curIndex, ref lastIndex);
            }
            else
            {
                curIndex = -groupCount;
                lastIndex = XtraGridHelper.GetLastDataRowIndInGrid(view);
            }

            int curDescrInd = 0;
            LastLevelGroupRowsInfoCache groupRowsCache = new LastLevelGroupRowsInfoCache(view);
            while (curIndex <= lastIndex) //(!XtraGridHelper.IsOutOfRangeRow(view, curIndex))
            {
                ExportPageDescriptor descr = new ExportPageDescriptor();

                // если текущая строка - строка данных..
                bool groupChanged;
                if (view.IsDataRow(curIndex))
                {
                    // принадлежит ли она предыдущей группе строк-группировок?
                    int parentRow = view.GetParentRowHandle(curIndex);
                    groupChanged = (descriptors.Count == 0) || (!descriptors[curDescrInd - 1].HeaderRows.Contains(parentRow));
                }
                else
                {
                    // если попали  на строку группировки - перемещаемся на первую строку данных
                    groupChanged = true;
                    curIndex = XtraGridHelper.GetFirstDataRowForGroup(view, curIndex);
                }

                // формируем описатели строк-группировок в зависимости от того, поменялась ли группа
                if (!groupChanged)
                {
                    // если не поменялась
                    BuildHeaderRowsFromPrevDescriptor(descriptors[curDescrInd - 1], descr);
                    // устанаваливаем строку с которой начать выделение следующего фрагмента
                    // равной следующей из предыдущего дескриптора
                    descr.FirstRow = descriptors[curDescrInd - 1].EndRow + 1;
                }
                else
                {
                    // если поменялась
                    XtraGridHelper.BuildHeaderRowsFromView(view, curIndex, descr.HeaderRows);
                    // устанавливаем строку с которой начать выделение следующего фрагмента
                    // равной ткущему индексу
                    descr.FirstRow = curIndex;
                }
                // определяем индекс последней строки фрагмента
                curIndex = DefineLastIndex(view, curIndex, lastIndex, groupRowsCache);
                descr.EndRow = curIndex;
                curIndex++;
                // добавляем созданный описатель в список
                descriptors.Add(descr);
                curDescrInd++;
            }             
        }

        /// <summary>
        /// Сформировать список описателей фрагментов
        /// </summary>
        /// <param name="view">View</param>
        /// <param name="exportParams">Параметры экспорта</param>
        /// <param name="mode">Режим экспорта</param>
        /// <returns>Список описателей</returns>
        public static List<ExportPageDescriptor> BuildDescriptors(GridView view, ExportParams exportParams,
            out ExportMode mode)
        {
            List<ExportPageDescriptor> result = new List<ExportPageDescriptor>();
            int curIndex;
            int viewRowCount = view.RowCount;

            int rowsToExport;
            if ((exportParams.Modes & ExportModes.SelectedOnly) == ExportModes.SelectedOnly)
            {
                rowsToExport = XtraGridHelper.CalcAllRowsCount(view, exportParams.SelectedRowInd);
                curIndex = exportParams.SelectedRowInd;
            }
            else
            {
                rowsToExport = viewRowCount;
                curIndex = 0;
            }

            #region Строк в гриде меньше максимально допустимого количества (ExportMode.Simple)
            // описатель будет один [0 .. view.RowCount - 1]
            if (rowsToExport <= MAX_EXCEL_ROWS)
            {
                BuildDescriptorsForSimpleMode(view, exportParams, result, curIndex, rowsToExport);
                mode = ExportMode.Simple;
                return result;
            }
            #endregion

            #region Строк много, группировки нет (ExportMode.FlatPaging)
            if (view.GroupedColumns.Count == 0)
            {
                BuildDescriptorsForFlatPagingMode(result, curIndex, viewRowCount);
                mode = ExportMode.FlatPaging;
                return result;
            }
            #endregion

            #region Самый сложный случай - строк много, есть группировка (ExportMode.GroupPaging)
            BuildDescriptorsForGroupPagingMode(view, exportParams, result, curIndex);
            mode = ExportMode.GroupPaging;
            return result;

            #endregion
        }
    }
}