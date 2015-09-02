using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.Data;
using Resto.Framework.Common;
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
                // работает только для полей у которых задан Tag
                if (e.Field != null && e.Field.Tag != null && !IsObjectCollapsed(e.Field, e.MinIndex))
                {
                    PivotGridField lastFieldWithValue;                    

                    Rectangle newRectangle = GetMergedCellRectangle(e, out lastFieldWithValue);

                    // прячем текст, если размер текста меньше ячейки
                    var size = e.Info.Graphics.MeasureString(e.DisplayText, e.Info.Appearance.Font);
                    bool showEmptyString = size.Width > newRectangle.Width && TreeMode;

                    e.Info.Bounds = newRectangle;
                    e.Painter.DrawObject(e.Info);

                    string displayText = showEmptyString ? string.Empty : lastFieldWithValue.GetDisplayText(GetFieldValue(lastFieldWithValue, e.MinIndex));

                    DrawElementText(e, newRectangle, displayText);
                    e.Handled = true;
                }
                // отрисовка остальных строк, когда данные схлопнуты и для итогов
                else if (e.Area == PivotArea.RowArea && (e.ValueType == PivotGridValueType.GrandTotal || e.Field != null))                
                {
                    DrawElementText(e, e.Bounds, e.DisplayText);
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

        /// <summary>
        /// Имя лейаута
        /// </summary>
        /// <remarks>Нужно для случаев, когда требуется сохранять леайут в файл с именем, отличным
        /// от имени по умолчанию. При установке данного свойства все дальнейшие операции с лейаутом
        /// (загрузка, сохранение) будут происходить в файле с соответствующим именем, а не в файле
        /// с именем по умолчанию</remarks>
        public string LayoutName
        {
            get
            {
                return layoutHelper == null ? string.Empty : layoutHelper.LayoutName;
            }
            set
            {
                if (CheckLayoutHelper(value))
                {
                    layoutHelper.LayoutName = value;
                }
            }
        }

        /// <summary>
        /// Признак того, что для данного грида есть сохранённый лейаут
        /// </summary>
        public bool SavedLayoutExists
        {
            get { return layoutHelper != null && layoutHelper.SavedLayoutExists(); }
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

        /// <summary>
        /// Возвращает границы ячейки, с учётом слияния пустых с последней заполненной.
        /// Если у нас пустая ячейка, то возвращаются границы последней заполненной плюс всех остальных пустых.
        /// </summary>
        private Rectangle GetMergedCellRectangle(PivotCustomDrawFieldValueEventArgs e, out PivotGridField lastFieldWithValue)
        {
            Rectangle rec = e.Bounds;

            int previousWidth = 0;
            int additionalWidth = 0;
            lastFieldWithValue = e.Field;

            if (e.ValueType == PivotGridValueType.Value)
            {
                // если пустая ячейка
                if (e.GetFieldValue(e.Field, e.MinIndex) == null)
                {
                    // определяем поле, в ячейке которого был текст и длину до этой ячейки (в обратную сторону)
                    for (int i = e.Field.AreaIndex - 1; i >= 0; i--)
                    {
                        var field = GetFieldByArea(PivotArea.RowArea, i);
                        if (field == null)
                        {
                            break;
                        }

                        previousWidth += field.Width;
                        if (GetFieldValue(field, e.MinIndex) != null)
                        {
                            lastFieldWithValue = field;
                            break;
                        }
                    }
                }

                // определяем длину далее следующих пустых ячеек
                for (int i = e.Field.AreaIndex + 1; i < GetFieldsByArea(PivotArea.RowArea).Count; i++)
                {
                    var field = GetFieldByArea(PivotArea.RowArea, i);
                    if (field == null)
                    {
                        break;
                    }

                    if (GetFieldValue(field, e.MinIndex) == null)
                    {
                        additionalWidth += field.Width;
                    }
                    else
                    {
                        break;
                    }
                }
            }

            // меняется начало ячейки для прорисовки и её длина 
            rec.Width += previousWidth;
            rec.X -= previousWidth;
            rec.Width += additionalWidth;

            return rec;
        }

        private void DrawElementText(PivotCustomDrawFieldValueEventArgs e, Rectangle newRectangle, string displayText)
        {
            const int inflateSize = -2;
            const int inflateIndicatorWidth = -14;

            // смещения, для точной отрисовки границ
            if ((e.Field != null && GetFieldByArea(PivotArea.RowArea, e.Field.AreaIndex + 1) == null) 
                || e.ValueType.In(PivotGridValueType.CustomTotal, PivotGridValueType.GrandTotal)
                || (e.Field != null && IsObjectCollapsed(e.Field, e.MinIndex)))
            {
                newRectangle.Width -= 1;
            }
            newRectangle.Y -= 1;

            Rectangle captionRect = newRectangle;
            captionRect.Inflate(inflateSize, inflateSize);
            // сдвигает текст если есть индикатор Collapse/Expand
            if (e.Field != null && e.ValueType != PivotGridValueType.CustomTotal && e.Field.Options.AllowExpand != DefaultBoolean.False)
            {
                captionRect.Inflate(inflateIndicatorWidth, 0);
            }

            e.Graphics.FillRectangle(e.ValueType == PivotGridValueType.Value ? cellBackColorSolidBrush : customTotalCellBackColorSolidBrush, newRectangle);
            e.Graphics.DrawRectangle(linesBackColorPen, newRectangle);

            var recCell = new Rectangle(captionRect.X, captionRect.Y, captionRect.Width, captionRect.Height);
            if (e.ValueType != PivotGridValueType.Value)
            {
                if (totalFont == null)
                {
                    totalFont = new Font(e.Info.Appearance.Font.FontFamily, e.Info.Appearance.Font.Size, FontStyle.Bold);
                }
                // выделяем итоги жирным шрифтом
                e.Appearance.DrawString(e.GraphicsCache, displayText, recCell, totalFont, e.Info.Appearance.GetStringFormat());
            }
            else
            {
                e.Appearance.DrawString(e.GraphicsCache, displayText, recCell, emptyStringFormat);
            }
            e.Painter.DrawIndicator(e.Info);
        }


        #endregion Private methods
    }
}
