using System.Collections;
using System.Collections.Generic;

using DevExpress.XtraExport;
using DevExpress.XtraGrid.Export;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace Resto.Framework.UI.Common.ExcelExport
{
    /// <summary>
    /// Потомок GridViewExportLink, позволяет удалять ненужные строки из кэша линка
    /// </summary>
    internal sealed class OverrideGridViewExportLink : GridViewExportLink
    {        
        private readonly ExportPageDescriptor exportDescriptor;
        private readonly GridView view;

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="view">View, для которого необходимо произвести экспорт</param>
        /// <param name="provider">Провайдер который будет осуществлять экспорт</param>
        /// <param name="exportDescriptor">Описатель фрагмента строк для экспорта</param>
        public OverrideGridViewExportLink(BaseView view, IExportProvider provider, ExportPageDescriptor exportDescriptor)
            : base(view, provider)
        {
            this.exportDescriptor = exportDescriptor;
            this.view = (GridView)view;
        }

        protected override int CalcCacheHeight()
        {
            // инициируем загрузку кэша строк
            base.CalcCacheHeight();
            // убираем лишнее
            ProcessRowsCache();
            // пересчитываем высоту (перезагрузки кэша не происходит)
            return base.CalcCacheHeight();
        }

        /// <summary>
        /// Проверить список группировок нижнего уровня (кандидатов на удаление) и отменить удаления тем
        /// группам, которые содержат видимые строки данных
        /// </summary>
        /// <param name="bottomLevelGroups">Список групп нижнего уровня (кандидатов на удаление)</param>
        /// <param name="rowsForDelete">Список строк для удаления</param>
        /// <param name="bottomLevelGroupsForLive">Список групп нижнего уровня которые должны быть показаны</param>
        private void CheckBottomLevelGroups(ICollection<int> bottomLevelGroups, List<int> rowsForDelete,
            ICollection<int> bottomLevelGroupsForLive)
        {
            List<int> forResurrect = new List<int>();
            foreach (int bottomLevelGroup in bottomLevelGroups)
            {
                bool isFantom = true;
                int childCount = view.GetChildRowCount(bottomLevelGroup);
                for (int i = childCount - 1; i >= 0; i--)
                {
                    int childInd = view.GetChildRowHandle(bottomLevelGroup, i);
                    if (rowsForDelete.BinarySearch(childInd) < 0)
                    {
                        isFantom = false;
                        break;
                    }
                }
                if (!isFantom)
                    forResurrect.Add(bottomLevelGroup);

            }
            foreach (int resurrectedGroup in forResurrect)
            {
                bottomLevelGroups.Remove(resurrectedGroup);
                if (!bottomLevelGroupsForLive.Contains(resurrectedGroup))
                    bottomLevelGroupsForLive.Add(resurrectedGroup);
            }
        }

        private enum ListAction { Remove, Add};

        /// <summary>
        /// Пройти от текущей группы вверх до корневого узла и поместить/удалить вершины в список
        /// </summary>
        /// <param name="allGroups">Список куда помещаются группы в процессе перебора</param>
        /// <param name="action">Действие, которое нужно произвести над группой</param>
        /// <param name="groupRowInd">Группа от которой начинать проход по дереву</param>
        private void MoveToTopLevelGroup(ICollection<int> allGroups, ListAction action, int groupRowInd)
        {
            if (action == ListAction.Add)
            {
                if (!allGroups.Contains(groupRowInd))
                    allGroups.Add(groupRowInd);
            }
            else
            {
                if (allGroups.Contains(groupRowInd))
                    allGroups.Remove(groupRowInd);
            }

            int parentGroupInd = view.GetParentRowHandle(groupRowInd);
            if (parentGroupInd == XtraGridHelper.BAD_ROW_INDEX)
                return;
            MoveToTopLevelGroup(allGroups, action, parentGroupInd);
        }

        /// <summary>
        /// По спискам групп нижнего уровня (удаленных и живых) создать список групп верхнего уровня которые нужно удалить
        /// </summary>
        /// <param name="bottomLevelGroupsForDelete">группы нижнего уровня, которые нужно удалить</param>
        /// <param name="topLevelGroupsForDelete">группы верхнего уровня которые нужно удалить</param>
        /// <param name="bottomLevelGroupsForLive">группы нижнего уровня которые нужно сохранить</param>
        private void CheckTopLevelGroups(IEnumerable<int> bottomLevelGroupsForDelete,
            ICollection<int> topLevelGroupsForDelete, IEnumerable<int> bottomLevelGroupsForLive)
        {
            // добавляем все группировки верхнего уровня, достижимые из удаляемых нижнего уровня
            foreach (int bottomLevelGroup in bottomLevelGroupsForDelete)
            {
                MoveToTopLevelGroup(topLevelGroupsForDelete, ListAction.Add, bottomLevelGroup);
            }
            // удаляем из этого списка все группировки верхнего уровня, достижимые из живых группировок нижнего уровня
            foreach (int bottomLevelGroup in bottomLevelGroupsForLive)
            {
                MoveToTopLevelGroup(topLevelGroupsForDelete, ListAction.Remove, bottomLevelGroup);
            }
        }


        /// <summary>
        /// Удаление всех ненужных нам строк
        /// </summary>
        private void ProcessRowsCache()
        {
            // создаем списки элементов, подлежащих удалению
            List<int> rowsForDelete = new List<int>();
            List<int> groupsForDelete = new List<int>();
            List<int> fantomGroupsList = new List<int>();
            List<int> groupsForLive = new List<int>();
            // для каждой строки из родительского кэша..
            foreach (int rowInd in fRows)
            {
                // ..если строка не является строкой-данных  - обрабатывать ее не нужно
                if (!view.IsDataRow(rowInd))
                {
                    continue;
                }
                // если входит в нужный нам диапазон - тоже не нужно
                bool needDelete = !((rowInd >= exportDescriptor.FirstRow) && (rowInd <= exportDescriptor.EndRow));
               // получаем родительскую строку нижнего уровня
               int parentRowInd = view.GetParentRowHandle(rowInd);

               if (needDelete)
               {
                    // проверки не пройдены, строку нужно удалить
                    // помещаем ее в список претендентов на удаление
                    rowsForDelete.Add(rowInd);
                    if (!groupsForDelete.Contains(parentRowInd))
                        // ..если нужно, помещаем их в список удаления строк-группировок нижнего уровня
                        groupsForDelete.Add(parentRowInd);
               }
               else
               {
                   if (!groupsForLive.Contains(parentRowInd))
                       groupsForLive.Add(parentRowInd);
               }
            }
            // проверяем, все ли группы нижнего уровня действительно нужно удалить
            rowsForDelete.Sort();
            CheckBottomLevelGroups(groupsForDelete, rowsForDelete, groupsForLive);
            // теперь формируем список групп верхнего уровня которые нужно удалить
            groupsForDelete.Sort();
            CheckTopLevelGroups(groupsForDelete, fantomGroupsList, groupsForLive);

            // удаляем ненужные строки и группы из кэша строк родительского класса
            // поскольку объемы большие, делаем следующим образом:
            // 1) формируем большой список всех строк которые нужно удалить (конкатенация трех служебных списков)
            rowsForDelete.AddRange(groupsForDelete);
            rowsForDelete.AddRange(fantomGroupsList);
            // 2) сортируем его для использования бинарного поиска
            rowsForDelete.Sort();
            // 3) формируем новый кэш строк, который будет помещен в родительский класс
            ArrayList newRows = new ArrayList(fRows.Count);
            // 4) добавляем туда только те строки из начального кэша, которых нет в нашем списке удаления
            foreach (int rowInd in fRows)
            {
                if (rowsForDelete.BinarySearch(rowInd) < 0)
                    newRows.Add(rowInd);
            }
            // 5) помещаем в родительский класс новый кэш строк
            fRows = newRows;
        }

    }

}