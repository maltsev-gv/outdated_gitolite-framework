using System;
using System.Collections;

using DevExpress.Data;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    public delegate object GetActualObjectDelegate(object oldObject);

    /// <summary>
    /// Режимы хранения состояния
    /// </summary>
    [Flags]
    public enum SaveModes
    {
        None = 0,
        Expanded = 1,
        Position = 2,
        All = Expanded | Position
    }

    /// <summary>
    /// Объект-хранитель состояни GridView.
    /// </summary>
    public sealed class GridViewStateSaver
    {        
        // сохраненное состояние
        private GridViewState savedState;

        /// <summary>
        /// Делегат сопоставления текущего объекта сохраненному. Должен быть определен в объектах просмотра, 
        /// которые полностью перестраивают DataSource
        /// </summary>
        public GetActualObjectDelegate OnGetActualObject;

        /// <summary>
        /// Проверка View на допустимость
        /// </summary>
        /// <param name="view">GridView</param>
        private static void CheckView(GridView view)
        {
            if (view == null)
                throw new RestoException("GridView must be defined");
        }

        /// <summary>
        /// Проверка View на пустоту
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        private static bool ViewIsEmpty(ColumnView view)
        {
            return (view.Columns.Count == 0) || (view.RowCount == 0);
        }

        #region Сохранение\восстановление состояния строк-группировок
        /// <summary>
        /// Сохранить состояние строк-группировок
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="state">состояние</param>
        private static void SaveExpanded(ColumnView view, GridViewState state)
        {
            if (view.GroupedColumns.Count == 0)
                return;
            // для всех строк-группировок..
            foreach (GroupRowInfo groupInfo in view.DataController.GroupInfo)
            {
                if (!groupInfo.Expanded) continue;
                // если строка "расхлопнута" - запоминает ее хэндл
                state.ExpandedGroupedRowsHandles.Add(groupInfo.Handle);
            }
        }

        /// <summary>
        /// Восстановить состояние строк-группировок
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="state">состояние</param>
        private static void RestoreExpanded(GridView view, GridViewState state)
        {
            // если грид не находится в режиме группировки или в нем нет данных - ничего не делаем
            if ((ViewIsEmpty(view)) ||
                (view.GroupedColumns.Count == 0))
                return;

            // сворачиваем все группы
            view.CollapseAllGroups();

            // разворачиваем те, которые были развернуты
            foreach (int expandedGroupRowHandle in state.ExpandedGroupedRowsHandles)
            {
                if (!view.IsValidRowHandle(expandedGroupRowHandle)) continue;
                view.ExpandGroupRow(expandedGroupRowHandle, false);
            }
        }
        #endregion

        #region Сохранение\восстановление позиции (границы видимой области, текущая строка и ячейка)

        // Позиция объекта (для внутренних целей)
        private enum ObjectPosition
        {
            Current = 0,
            Next = 1,
            Prev = 2
        }

        /// <summary>
        /// Получить объект, соответствующий определенной строке из источника данных
        /// </summary>
        /// <param name="datasource">источник данных</param>
        /// <param name="view">GridView</param>
        /// <param name="rowHandle">Хэндл строки, относительно которой получается объект</param>
        /// <param name="position">Позиция объекта (текущий, предыдущий, следующий)</param>
        /// <returns></returns>
        private static object GetDataSourceObject(IList datasource, ColumnView view, int rowHandle,
            ObjectPosition position)
        {
            if ((datasource == null) || (view == null))
                return null;

            int nestedRowIndex;
            // получаем индекс строки на экране
            int visibleIndex = view.GetVisibleIndex(rowHandle);
            // в зависимости от искомой позиции..
            switch (position)
            {
                // ..передвигаемся на следующую строку
                case ObjectPosition.Next:
                    nestedRowIndex = view.GetNextVisibleRow(visibleIndex);
                    break;
                // ..передвигаемся на предыдущую
                case ObjectPosition.Prev:
                    nestedRowIndex = view.GetPrevVisibleRow(visibleIndex);
                    break;
                // ..остаемся на месте
                default:
                    nestedRowIndex = visibleIndex;
                    break;
            }

            if (nestedRowIndex == DataController.InvalidRow)
                return null;

            // по полученному индексу получаем хэнлд строки
            int nestedRowHandle = view.GetVisibleRowHandle(nestedRowIndex);
            if (nestedRowHandle == DataController.InvalidRow)
                return null;

            // получаем индекс объекта в источнике данных
            int dsIndex = view.GetDataSourceRowIndex(nestedRowHandle);
            // возвращаем объект из источника
            if ((dsIndex >= 0) && (dsIndex < datasource.Count))
                return datasource[dsIndex];

            return null;
        }

        /// <summary>
        /// Сохранение позиции
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="state">сохраненное состояние</param>
        private static void SavePosition(GridView view, GridViewState state)
        {
            // сохраняем индекс первой видимой на экране строки
            state.TopRowVisibleIndex = view.TopRowIndex;
            // сохраняем хэндл активной строки
            state.SelectedRowHandle = view.FocusedRowHandle;
            // сохраняем текущий, предыдущий и следующий объект источника данных 
            // (в соответсвии с положением строк на экране)
            IList datasource = view.DataSource as IList;
            if (datasource != null)
            {
                state.CurrentObject = GetDataSourceObject(
                    datasource, view, view.FocusedRowHandle, ObjectPosition.Current);
                state.NextObject = GetDataSourceObject(
                    datasource, view, view.FocusedRowHandle, ObjectPosition.Next);
                state.PrevObject = GetDataSourceObject(
                    datasource, view, view.FocusedRowHandle, ObjectPosition.Prev);
            }
            // сохраняем позицию горизонтального скроллера
            state.HScrollPosition = view.LeftCoord;
            // сохраняем индекс активной колонки
            state.SelectedColumnIndex = view.FocusedColumn == null ? -1 : view.FocusedColumn.VisibleIndex;

            state.DataSource = datasource;
        }

        /// <summary>
        /// Восстановить активную строку по сохраненному объекту источника данных
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="datasource">Источник данных</param>
        /// <param name="dataSourceObject">сохраненный объект источника данных</param>
        /// <returns>true - успешно установлена / false - не установлена</returns>
        private bool ActivateDataSourceObjectRow(GridView view, IList datasource,
            object dataSourceObject)
        {
            if (dataSourceObject == null)
                return false;
            // если клиент определил обработчик коррекции объекта..
            if (OnGetActualObject != null)
                // корректируем объект в соответствии с текщим состоянием источника данных
                dataSourceObject = OnGetActualObject(dataSourceObject);

            // получаем индекс объекта в источнике данных
            int dsIndex = datasource.IndexOf(dataSourceObject);
            if (dsIndex < 0)
                return false;
            // получаем строку, соответствующую объекту
            int rowHandle = view.GetRowHandle(dsIndex);
            if (rowHandle == DataController.InvalidRow)
                return false;
            // делаем полученную строку активной
            view.FocusedRowHandle = rowHandle;
            // если она не видима - делаем видимой
            if (view.IsRowVisible(rowHandle) != RowVisibleState.Visible)
                view.MakeRowVisible(rowHandle, true);
            return true;
        }

        /// <summary>
        /// Восстановить активную строку по сохраненному состоянию
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="state">сохраненное состояние</param>
        private void RestorePositionByDataSource(GridView view, GridViewState state)
        {
            IList datasource = view.DataSource as IList;

            if (datasource == null)
                return;

            // пытаемся восстановить строку, которая была активной
            if (!ActivateDataSourceObjectRow(view, datasource, state.CurrentObject))
            {
                // если не получилось - следующую
                if (!ActivateDataSourceObjectRow(view, datasource, state.NextObject))
                {
                    // если опять не получилось - предыдущую
                    if (!ActivateDataSourceObjectRow(view, datasource, state.PrevObject))
                    {
                        ActivateDataSourceObjectRow(
                            view,
                            datasource,
                            view.GetRow(view.GetVisibleRowHandle(view.TopRowIndex)));
                    }
                }
            }
        }

        /// <summary>
        /// Восстановить активную строку и ее положение на экране
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="state">сохраненное состояние</param>
        private void RestorePosition(GridView view, GridViewState state)
        {
            // если в гриде не данных - ничего не делаем
            if (ViewIsEmpty(view))
                return;

            // для первоначальной инициализации устанавливаем верхнюю видимую строку
            view.TopRowIndex = state.TopRowVisibleIndex;

            object newOobject;
            //если в процессе обновления добавилась ровно одна строка
            if (GetDataSourcesDifferenceDif(view.DataSource as IList, state.DataSource, out newOobject) == 1
                && ActivateDataSourceObjectRow(view, view.DataSource as IList, newOobject))
            {}
            // была выделена строка-группировка
            else if (state.SelectedRowHandle < 0)
            {
                // если она сохранилась - делаем ее активной
                if (view.IsValidRowHandle(state.SelectedRowHandle))
                {
                    view.FocusedRowHandle = state.SelectedRowHandle;
                }
                // иначе - пытаемся сделать активной предыдущую или следующую
                else
                {
                    RestorePositionByDataSource(view, state);
                }
            }
            // была выделена строка данных - восстанавливаем по положению объекта в источнике данных
            else
            {
                RestorePositionByDataSource(view, state);
            }
            // восстанавливаем позицию горизонтального скроллера
            view.LeftCoord = state.HScrollPosition;
            // восстанавливаем активную колонку
            if ((state.SelectedColumnIndex >= 0) && (state.SelectedColumnIndex < view.Columns.Count))
                view.FocusedColumn = view.Columns[state.SelectedColumnIndex];
        }

        /// <summary>
        /// Находит количество различающихся обьктов в старом и новом источниках данных
        /// </summary>
        /// <param name="newDataSource">новый источник данных</param>
        /// <param name="oldDataSource">старый источник данных</param>
        /// <param name="newObject">новый добавленый обьект</param>
        /// <returns>количество различающихся значений</returns>
        private static int GetDataSourcesDifferenceDif(IList newDataSource, IList oldDataSource, out object newObject)
        {
            newObject = null;
            int dif = 0;
            if (oldDataSource != null && newDataSource != null)
            {
                foreach (object obj in newDataSource)
                {
                    if (!oldDataSource.Contains(obj))
                    {
                        dif++;
                        newObject = obj;
                    }
                }
                if (newDataSource.Count - oldDataSource.Count != dif)
                {
                    dif = int.MaxValue;
                }
            }
            return dif;
        }

        #endregion

        #region Общие методы сохранения\восстановления
        /// <summary>
        /// Сохранить состояние GridView
        /// </summary>
        /// <param name="view">GridView</param>
        public void SaveState(GridView view)
        {
            SaveState(view, SaveModes.All);
        }

        /// <summary>
        /// Сохранить состояние GridView
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="mode">параметры сохранения</param>
        public void SaveState(GridView view, SaveModes mode)
        {
            CheckView(view);
            savedState = new GridViewState();
            // сохраняем групипровку
            //if ((mode & SaveModes.Grouping) == SaveModes.Grouping)
            //    SaveGrouping(view, savedState);
            // сохраняем состояние строк-группировок
            if ((mode & SaveModes.Expanded) == SaveModes.Expanded)
                SaveExpanded(view, savedState);
            // сохраняем позицию
            if ((mode & SaveModes.Position) == SaveModes.Position)
                SavePosition(view, savedState);
        }

        /// <summary>
        /// Восстановить состояние GridView
        /// </summary>
        /// <param name="view">GridView</param>
        public void RestoreState(GridView view)
        {
            RestoreState(view, SaveModes.All);
        }

        /// <summary>
        /// Восстановить состояние GridView
        /// </summary>
        /// <param name="view">GridView</param>
        /// <param name="mode">параметры восстановления</param>
        public void RestoreState(GridView view, SaveModes mode)
        {
            CheckView(view);
            if (savedState == null) return;
            view.BeginUpdate();
            try
            {
                // восстанавливаем группировку
                //if ((mode & SaveModes.Grouping) == SaveModes.Grouping)
                //    RestoreGrouping(view, savedState);
                // восстанавливаем состояние строк-группировок
                if ((mode & SaveModes.Expanded) == SaveModes.Expanded)
                    RestoreExpanded(view, savedState);
                // восстанавливаем позицию
                if ((mode & SaveModes.Position) == SaveModes.Position)
                    RestorePosition(view, savedState);
            }
            finally
            {
                savedState = null;
                view.EndUpdate();
            }
        }
        #endregion
    }
}