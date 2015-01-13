using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.Data;
using Resto.Framework.GuiCommon.Controls;

namespace Resto.Framework.UI.Common
{
    public class RestoPivotGrid : PivotGridControl
    {
        #region Data members

        public event EventHandler<FieldExpandedEventArgs> FieldExpandedAll;

        private int maxRowAreaColumnWidthInTreeMode = 30;
        private bool mergeEmptyCellsInRowHeaderArea;
        private SolidBrush cellBackColorSolidBrush;
        private SolidBrush customTotalCellBackColorSolidBrush;
        private Pen linesBackColorPen;
        private StringFormat emptyStringFormat;
        private Font totalFont;

        private BaseLayoutSaveHelper layoutHelper;
        private bool isSaveLayout = true;

        #endregion Data members

        #region Constructor

        public RestoPivotGrid()
        {
            CellFilters = new List<IPivotGridFilter>();

            CustomFieldValueCells += OnCustomFieldValueCells;
            CustomDrawFieldValue += OnCustomDrawFieldValue;  
            FieldAreaChanged += OnFieldAreaChanged;
            MouseMove += OnMouseMove;          
        }

        #endregion Constructor

        #region Properties

        [Category("Resto")]
        [Description("Максимальный размер колонки в RowHeaderArea при включенном режиме TreeMode.")]
        public int MaxRowAreaColumnWidthInTreeMode
        {
            set
            {
                maxRowAreaColumnWidthInTreeMode = value;
            }
            get
            {
                return maxRowAreaColumnWidthInTreeMode;
            }
        }

        /// <summary>
        /// Включен ли компактный режим.
        /// </summary>
        public bool TreeMode
        {
            get; set;
        }

        [Category("Resto")]
        [Description("Объединяет все пустые ячейки с последней заполненной в RowHeaderArea. У данных ячеек Tag не должен быть равен <Null>.")]
        public bool MergeEmptyCellsInRowHeaderArea
        {
            get { return mergeEmptyCellsInRowHeaderArea; }
            set
            {
                mergeEmptyCellsInRowHeaderArea = value;
            }
        }

        /// <summary>
        /// Возвращает типизированную коллекцию полей.
        /// </summary>
        public virtual PivotGridField[] PivotGridFields
        {
            get { return Fields.Cast<PivotGridField>().ToArray(); }
        }

        /// <summary>
        /// Фильтры ячеек (строк)ю
        /// </summary>
        public List<IPivotGridFilter> CellFilters { private set; get; }

        public bool IsCustomFieldUniqueValuesEnabled { get { return CustomFieldUniqueValues != null; } }

        [Category("Resto")]
        [Description("Событие получения уникальных значений поля.")]
        public event EventHandler<PivotGridCustomFieldUniqueValuesEventArgs> CustomFieldUniqueValues;

        [DefaultValue(true)]
        [Category("Resto")]
        public bool IsSaveLayout
        {
            get { return isSaveLayout; }
            set
            {
                isSaveLayout = value;
                if (layoutHelper != null)
                {
                    layoutHelper.IsSaveLayout = value;
                }
            }
        }

        #endregion Properties

        #region Overriden members

        protected override void OnEndInit()
        {
            base.OnEndInit();

            cellBackColorSolidBrush = new SolidBrush(PaintAppearance.Cell.BackColor);
            customTotalCellBackColorSolidBrush = new SolidBrush(PaintAppearance.CustomTotalCell.BackColor);
            linesBackColorPen = new Pen(PaintAppearance.Lines.BackColor);
            emptyStringFormat = new StringFormat();
        }

        protected override PivotGridViewInfoData CreateData()
        {
            return new RestoPivotGridViewInfoData(this);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {            
            var key = keyData & (~Keys.Modifiers);
            var modifier = keyData & Keys.Modifiers;

            if (key == Keys.Tab)
            {
                if (VisualItems.ColumnCount == FocusedCell.X + 1 && VisualItems.RowCount == FocusedCell.Y + 1 && modifier != Keys.Shift)
                {
                    return Parent.SelectNextControl(this, true, true, true, true);
                }
                if (FocusedCell.X == 0 && FocusedCell.Y == 0 && modifier == Keys.Shift)
                {
                    return Parent.SelectNextControl(this, false, true, true, true);
                }
                return false;
            }
            return base.ProcessDialogKey(keyData);
        }

        #endregion Overriden members              
        
        #region Event handlers

        internal void RaiseFieldExpandedAll(PivotGridFieldBase field, bool expanded)
        {
            if (FieldExpandedAll != null)
            {
                FieldExpandedAll(this, new FieldExpandedEventArgs((PivotGridField) field, expanded));
            }
        }

        protected void OnCustomFieldUniqueValues(PivotGridCustomFieldUniqueValuesEventArgs args)
        {
            var handler = CustomFieldUniqueValues;
            if (handler != null)
                handler(this, args);
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (TreeMode)
            {
                var hi = CalcHitInfo(e.Location);

                if (hi != null && hi.ValueInfo != null && hi.ValueInfo.Field != null)
                {
                    if (hi.HitTest == PivotGridHitTest.Value && hi.ValueInfo.Field.Area == PivotArea.RowArea)
                    {
                        OptionsCustomization.AllowResizing = false;
                    }
                    else
                    {
                        OptionsCustomization.AllowResizing = true;
                    }
                }
            }
        }

        private void OnFieldAreaChanged(object sender, PivotFieldEventArgs pivotFieldEventArgs)
        {
            if (TreeMode)
            {
                EnableTreeMode(true);
            }
        }


        private void OnCustomDrawFieldValue(object sender, PivotCustomDrawFieldValueEventArgs e)
        {
            if (mergeEmptyCellsInRowHeaderArea)
            {
                if (!MergeEmptyRowHeaderAreaCells(e))
                {
                    return;
                }

                // перерисовываем RowArea
                if (e.Area == PivotArea.RowArea)
                {
                    var rec = e.Info.Bounds;
                    rec.Offset(-1, -1);
                    e.Graphics.FillRectangle(e.ValueType == PivotGridValueType.Value ? cellBackColorSolidBrush : customTotalCellBackColorSolidBrush, rec);
                    e.Graphics.DrawRectangle(linesBackColorPen, rec);

                    if (e.Info.Bounds.Width == maxRowAreaColumnWidthInTreeMode && TreeMode)
                    {
                        // пустые названия групп в Компактном режиме
                        e.Appearance.DrawString(e.GraphicsCache, "", new Rectangle(e.Info.CaptionRect.X, e.Info.CaptionRect.Y, e.Bounds.Width, e.Bounds.Height));
                    }
                    else
                    {
                        var recCell = new Rectangle(e.Info.CaptionRect.X, e.Info.CaptionRect.Y, rec.Width, rec.Height);
                        if (e.ValueType != PivotGridValueType.Value)
                        {
                            if (totalFont == null)
                            {
                                totalFont = new Font(e.Info.Appearance.Font.FontFamily, e.Info.Appearance.Font.Size, FontStyle.Bold);
                            }
                            // выделяем итоги жирным шрифтом
                            e.Appearance.DrawString(e.GraphicsCache, e.DisplayText, recCell, totalFont, e.Info.Appearance.GetStringFormat());
                        }
                        else
                        {
                            e.Appearance.DrawString(e.GraphicsCache, e.DisplayText, recCell, emptyStringFormat);
                        }
                    }
                    e.Painter.DrawIndicator(e.Info);
                    e.Handled = true;
                }
            }
        }

        private void OnCustomFieldValueCells(object sender, PivotCustomFieldValueCellsEventArgs e)
        {
            CustomFieldValueCellsFilter(e, CellFilters);
        }

        #endregion Event handlers

        #region Public methods

        /// <summary>
        /// В зависимости от фалага вкл./выкл. компактный режим.
        /// </summary>
        public void EnableTreeMode(bool enable)
        {           
            if (!enable)
            {
                BestFit(PivotArea.RowArea);
            }
            else
            {
                totalFont = null;
                if (TreeMode)
                {
                    BestFit(PivotArea.RowArea);
                }

                const int offset = 10;
                var fieldsTree = GetFieldsByArea(PivotArea.RowArea).Where(f => f.Tag != null).ToList();
                var fields = GetFieldsByArea(PivotArea.RowArea).Where(f => f.Tag == null).ToList();

                if (fieldsTree.Any())
                {
                    var fieldWithMaxWidth = fieldsTree.MaxBy(f => (f.AreaIndex - fields.Count) * maxRowAreaColumnWidthInTreeMode + f.Width).First();
                    var maxWidth = (fieldWithMaxWidth.AreaIndex - 1) * maxRowAreaColumnWidthInTreeMode + fieldWithMaxWidth.Width;
                    var maxWidthRowArea = (fieldsTree.Count) * maxRowAreaColumnWidthInTreeMode;

                    foreach (var pivotGridField in fieldsTree)
                    {
                        pivotGridField.Width = maxRowAreaColumnWidthInTreeMode;
                    }

                    // необходимо увеличить длину последней колонки, если самая максимальная из предыдущих может выйти за пределы всей области
                    if (maxWidth >= maxWidthRowArea)
                    {
                        fieldsTree.TakeLast(1).First().Width += maxWidth - maxWidthRowArea;
                    }
                    fieldsTree.TakeLast(1).First().Width += offset;
                }
            }
            OptionsCustomization.AllowResizing = !enable;
            TreeMode = enable;
        }

        /// <summary>
        /// Метод выставляет наиболее подходящий размер, для указанной области.
        /// </summary>
        public void BestFit(PivotArea area)
        {
            if (area == PivotArea.ColumnArea)
            {
                BestFitColumnArea();
            }
            else if (area == PivotArea.RowArea)
            {
                BestFitRowArea();
            }
            else if (area == PivotArea.DataArea)
            {
                BestFit();
            }
        }

        #endregion Public methods

        #region Методы управления состоянием Layout
        public void LoadLayout(string uniqueLayoutName = null)
        {
            using (this.WithoutLayout())
            {
                if (CheckLayoutHelper(uniqueLayoutName))
                {
                    layoutHelper.LoadLayout();
                }
            }
        }

        public void SaveLayout(string uniqueLayoutName = null)
        {
            using (this.WithoutLayout())
            {
                if (CheckLayoutHelper(uniqueLayoutName))
                {
                    layoutHelper.SaveLayout();
                }
            }
        }

        private bool CheckLayoutHelper(string uniqueLayoutName)
        {
            if (layoutHelper == null)
            {
                try
                {
                    layoutHelper = LayoutSaveHelperBuilder.CreateLayoutSaveHelper(this,
                                                                                  null,
                                                                                  false,
                                                                                  uniqueLayoutName ??
                                                                                  (GetDefaultLayoutName()));
                    layoutHelper.IsSaveLayout = isSaveLayout;
                }
                catch (Exception)
                {
                    return false;
                }
            }
            return true;
        }

        #endregion

        #region Private methods

        private string GetDefaultLayoutName()
        {
            return Parent != null ? Parent.Name : string.Empty;
        }

        internal object[] GetCustomFieldUniqueValue(PivotGridFieldBase field)
        {
            var args = new PivotGridCustomFieldUniqueValuesEventArgs(field);
            OnCustomFieldUniqueValues(args);
            return args.Values;
        }

        /// <summary>
        /// Выполняет фильтрацию строк.
        /// Удалённая ячейка строки, приводит к удалению всей строки.
        /// </summary>
        private void CustomFieldValueCellsFilter(PivotCustomFieldValueCellsEventArgs e, List<IPivotGridFilter> filters)
        {
            if (filters.Any())
            {
                filters.Where(f => f != null).ForEach(f => f.Prepare(e));
            }

            var removedCells = new List<FieldValueCell>();

            for (var i = e.GetCellCount(false) - 1; i >= 0; i--)
            {
                var cell = e.GetCell(false, i);

                if (cell == null || cell.Field == null) continue;

                if (mergeEmptyCellsInRowHeaderArea && Equals(cell.Value, null) && cell.ValueType == PivotGridValueType.CustomTotal)
                {
                    // скрываем итоги для пустых ячеек
                    e.Remove(cell);
                }

                if (filters.Any())
                {
                    foreach (var filter in filters)
                    {
                        var unnecessaryCell = filter.GetUnnecessaryCell(cell);

                        if (unnecessaryCell != null)
                        {
                            removedCells.AddRange(unnecessaryCell);
                        }
                    }
                }
            }

            if (removedCells.Any())
            {
                removedCells.Distinct().OrderBy(c => c.MinIndex).ForEach(c => e.Remove(c));
            }
        }

        private bool MergeEmptyRowHeaderAreaCells(PivotCustomDrawFieldValueEventArgs e)
        {
            // Merge empty cells
            if (e.Field != null && e.Field.Tag != null && !IsObjectCollapsed(e.Field, e.MinIndex) && e.ValueType == PivotGridValueType.Value)
            {
                if (e.GetFieldValue(e.Field, e.MinIndex) == null)
                {
                    e.Handled = true;
                    return false;
                }

                var fields = GetFieldsByArea(PivotArea.RowArea);

                if (e.MaxIndex >= e.MinIndex)
                {
                    var rec = e.Bounds;
                    var width = 0;

                    for (var i = e.Field.AreaIndex + 1; i <= fields.Select(f => f.AreaIndex).DefaultIfEmpty(0).Max(); i++)
                    {
                        var field = GetFieldsByArea(PivotArea.RowArea).First(f => f.AreaIndex == i);
                        if (GetFieldValue(field, e.MinIndex) == null)
                        {
                            width += field.Width;
                        }
                        else
                        {
                            break;
                        }
                    }
                    rec.Width += width;
                    if (width > 0)
                    {
                        e.Info.Bounds = rec;
                        rec.Inflate(-3, 0);
                        e.Info.CaptionRect = rec;
                    }
                }
                var size = e.Info.Graphics.MeasureString(e.DisplayText, e.Info.Appearance.Font);
                e.Info.Caption = (size.Width > e.Info.CaptionRect.Width) && TreeMode ? "" : e.DisplayText;
                e.Painter.DrawObject(e.Info);
                e.Handled = true;
            }
            return true;
        }

        #endregion Private methods
    }
}
