using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using DevExpress.Data;
using DevExpress.Data.Mask;
using DevExpress.Utils;
using DevExpress.Utils.Text;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Printing;
using DevExpress.XtraPrinting;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Properties;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Вспомогательный класс, обеспечивающий дополнительную обработку ячеек при экспорте в Excel.
    /// На самом деле весь код из этого класса должен быть в классах <see cref="RestoGridViewPrintInfo"/>
    /// и <see cref="RestoBandedGridViewPrintInfo"/>, но для этого пришлось бы его полностью сдублировать
    /// </summary>
    /// <remarks>
    /// В настоящий момент используется для трёх случаев:
    /// 
    /// 1) Форматирование числовых полей
    /// По умолчанию при экспорте DevExpress'овских гридов в Excel числовым значениям
    /// выставляется точность два знака после запятой, независимо от формата поля (DisplayFormat.FormatString).
    /// 
    /// Простого способа задавать точность при экспорте нет; есть непростой: для нужных полей назначать
    /// в качестве Editor'а наследника класса RepositoryItem, у которого перекрыт метод GetBrick,
    /// в котором задаётся нужный формат числа в свойстве XlsxFormatString (исходный пример
    /// здесь:  https://www.devexpress.com/Support/Center/Example/Details/E3733).
    /// 
    /// Вместо того, чтобы искать все поля, где нужно особое форматирование и вручную назначать им
    /// Editor'ов, лучше делать это централизованно - в <see cref="RestoGridView"/> (это подразумевает,
    /// что везде, где нужен экспорт в Excel, нужно использовать связку наших контролов
    /// <see cref="RestoGrid"/>+<see cref="RestoGridView"/>)
    /// 
    /// 2) Использование кастомных форматтеров (ICustomFormatter, см. https://jira.iiko.ru/browse/RMS-37962)
    /// 
    /// 3) Для boolean-полей: замена текста по умолчанию "Отмечено" / "Неотмечено" на более легковоспринимаемые "Да" / "Нет"
    /// </remarks>
    public class RestoGridExportFormatter
    {
        /// <summary>
        /// Культура, используемая для форматирования чисел (текущая культура бека)
        /// </summary>
        public static CultureInfo XlsFormattingCulture;

        /// <summary>
        /// Экземпляр <see cref="IGridViewPrintInfo"/>, использующий данный класс при экспорте
        /// </summary>
        private readonly IGridViewPrintInfo printInfo;

        internal RestoGridExportFormatter(IGridViewPrintInfo printInfo)
        {
            this.printInfo = printInfo;
        }

        /// <summary>
        /// При экспорте ячейки грида проверяем, нужно ли ей задавать особое форматирование,
        /// и если нужно - назначаем соответствующий Editor, обеспечивающий корректный экспорт
        /// </summary>
        internal void PrintRowCell(int rowHandle, GridCellInfo cell, Rectangle r)
        {
            var defaultEditor = cell.Editor; // запоминаем перед экспортом Editor по умолчанию
            try
            {
                // назначаем альтернативный Editor, если нужно
                cell.Editor = GetCustomEditor(cell.Column.DisplayFormat, cell.Editor);

                printInfo.BasePrintRowCell(rowHandle, cell, r);
            }
            finally
            {
                cell.Editor = defaultEditor; // восстанавливаем Editor после экспорта
            }
        }

        /// <summary>
        /// По формату поля определяет, нужна ли ей специальная обработка, и если нужна - возвращает
        /// соответствующий Editor. Либо возвращает Editor по умолчанию, если специальная обработка не нужна.
        /// </summary>
        /// <param name="formatInfo">Информация о формате поля</param>
        /// <param name="defaultEditor">Editor по умолчанию</param>
        [NotNull]
        private RepositoryItem GetCustomEditor(FormatInfo formatInfo, RepositoryItem defaultEditor)
        {
            // Для boolean-полей заменяем текст "Отмечено" / "Неотмечено" на "Да" / "Нет"
            var checkEditor = defaultEditor as RepositoryItemCheckEdit;
            if (checkEditor != null)
            {
                checkEditor.DisplayValueChecked = Resources.Yes;
                checkEditor.DisplayValueUnchecked = Resources.No;
                return checkEditor;
            }

            if (!(defaultEditor is RepositoryItemTextEdit))
            {
                return defaultEditor;
            }

            RepositoryItem result = null;

            var xlsxFormatString = FormatInfoToXlsxFormatString(formatInfo);
            // здесь разница между null и пустой строкой принципиальна, поэтому проверяем именно на null,
            // а не string.IsNullOrEmpty
            if (xlsxFormatString != null)
            {
                result = new RepositoryItemTextBrickBuilder(textBrick => textBrick.XlsxFormatString = xlsxFormatString);
            }
            else if (formatInfo.FormatType == FormatType.Custom && formatInfo.Format != null)
            {
                // Если у поля есть какой-то форматтер ICustomFormatter, используем его (RMS-37962)
                result = new RepositoryItemTextBrickBuilder(textBrick => textBrick.TextValue = textBrick.Text);
            }

            if (result == null)
            {
                // Если не требуется никакая специальная обработка, возвращаем Editor по умолчанию
                result = defaultEditor;
            }
            else
            {
                result.Assign(defaultEditor);
            }

            return result;
        }

        /// <summary>
        /// Проверяет, нужно ли какое-то специальное форматировние числа при экспорте в Excel,
        /// и если нужно, возвращает соответствующую строку формата. Если форматирование по
        /// умолчанию подходит, то возвращает <c>null</c>
        /// </summary>
        /// <param name="formatInfo">Формат поля в гриде</param>
        private string FormatInfoToXlsxFormatString(FormatInfo formatInfo)
        {
            // По умолчанию при экспорте в Excel числам выставляется точность два знака после запятой.
            // Поэтому для полей с форматом "n2" и "f2" ничего делать не нужно - поведение по умолчанию
            // подходит. Для других форматов полей задаём формат экспорта принудительно.
            return (formatInfo.FormatType == FormatType.Numeric) && formatInfo.FormatString.NotIn("n2", "f2")
                ? NumericFormatter.Expand(formatInfo.FormatString, XlsFormattingCulture)
                : null;
        }

        #region Footers export

        /// <summary>
        /// При экспорте итогов групп и общих итогов возникает та же проблема с форматом чисел.
        /// Её приходится обрабатывать отдельно. Аналогично, необходимо задавать свойство XlsxFormatString
        /// для создаваемых TextBrick'ов. К сожалению подходящих методов, которые можно было бы перекрыть
        /// и доработать, нет (подошёл бы метод DrawTextBrick, но он невиртуальный), поэтому пришлось переписать
        /// виртуальные методы <see cref="PrintFooterPanel"/> и <see cref="PrintRowFooterCore"/> и в них
        /// добавить необходимую обработку TextBrick'ов. Код в этих двух методах полностью скопирован из
        /// базового класса (т.е. он не наш, а DevExpress'овский), приведён в порядок код-стайл,
        /// и в них добавлено только по одной строке, в которой задаётся значение свойства XlsxFormatString.
        /// Также скопированы несколько private и internal методов, которые нужны для работы этим двум.
        /// Решение некрасивое, но альтернативных нет, DevExpress сами также предлагают идти этим путём
        /// (https://www.devexpress.com/Support/Center/Question/Details/Q517250)
        /// </summary>
        internal void PrintFooterPanel(IBrickGraphics graph)
        {
            if (!printInfo.View.OptionsPrint.PrintFooter)
            {
                return;
            }

            int val2 = 0;
            foreach (var printColumnInfo in printInfo.Columns)
            {
                if (ColumnHasSummary(printColumnInfo.Column))
                {
                    val2 = Math.Max(printColumnInfo.Column.Summary.ActiveCount, val2);
                }
            }
            if (val2 == 0)
            {
                return;
            }

            int footerPanelHeight = printInfo.GetFooterPanelHeight();

            var rectangle = Rectangle.Empty;
            int num2 = footerPanelHeight * printInfo.RowLineCount * val2;
            rectangle.Y = printInfo.Y;
            rectangle.X = printInfo.Indent;
            rectangle.Height = num2;
            rectangle.Width = printInfo.MaxRowWidth;
            printInfo.SetDefaultBrickStyle(graph, printInfo.Bricks["FooterPanel"]);
            var panelBrick = (IPanelBrick)printInfo.DrawBrick(graph, "PanelBrick", rectangle);
            panelBrick.SeparableHorz = true;
            IList bricks = panelBrick.Bricks;
            printInfo.UsePanelBrickDisableDrawing = true;
            var brickStyle = (BrickStyle)printInfo.Bricks["FooterPanel"].Clone();
            brickStyle.Padding = new PaddingInfo(2, 2, 0, 0);
            graph.DefaultBrickStyle = brickStyle;
            foreach (PrintColumnInfo printColumnInfo in printInfo.Columns)
            {
                if (!ColumnHasSummary(printColumnInfo.Column))
                {
                    continue;
                }

                for (int index = 0; index < printColumnInfo.Column.Summary.ActiveCount; ++index)
                {
                    rectangle.X = printColumnInfo.Bounds.X + printInfo.Indent;
                    rectangle.Y = printColumnInfo.RowIndex * footerPanelHeight * val2 + footerPanelHeight * index;
                    rectangle.Width = printColumnInfo.Bounds.Width;
                    rectangle.Height = footerPanelHeight * printColumnInfo.RowCount;
                    rectangle.X -= printInfo.Indent;
                    GridSummaryItem activeItem = GetSummaryActiveItem(printColumnInfo.Column.Summary, index);
                    string text = StringPainter.Default.RemoveFormat(activeItem.GetDisplayText(activeItem.SummaryValue, false), true);
                    ITextBrick textBrick = printInfo.DrawTextBrick(graph, text, rectangle);
                    textBrick.TextValue = activeItem.SummaryValue;
                    textBrick.TextValueFormatString = activeItem.DisplayFormat;
                    ((TextBrick)textBrick).XlsxFormatString = FormatInfoToXlsxFormatString(printColumnInfo.Column.DisplayFormat); // It's a place where the magic happens
                    bricks.Add(textBrick);
                }
            }

            printInfo.Y = printInfo.Y + num2;
            printInfo.UsePanelBrickDisableDrawing = false;
        }

        internal void PrintRowFooterCore(int prevRowHandle, int level, int fcount)
        {
            int groupFooterHeight = printInfo.GetGroupFooterHeight();

            var rectangle = Rectangle.Empty;
            for (int i = 0; i < fcount; ++i)
            {
                printInfo.View.GetParentRowHandle(prevRowHandle);
                if (printInfo.View.OptionsPrint.ExpandAllGroups || printInfo.View.GetRowExpanded(prevRowHandle)
                    || printInfo.View.OptionsView.GroupFooterShowMode == GroupFooterShowMode.VisibleAlways)
                {
                    rectangle.X = printInfo.Indent + level * printInfo.ViewViewInfo.LevelIndent;
                    rectangle.Width = printInfo.MaxRowWidth - rectangle.Left;
                    rectangle.Y = printInfo.Y;
                    rectangle.Height = groupFooterHeight * printInfo.RowLineCount + 2;
                    printInfo.SetDefaultBrickStyle(printInfo.Graph, printInfo.Bricks["GroupFooter"]);
                    var panelBrick = (IPanelBrick)printInfo.DrawBrick(printInfo.Graph, "PanelBrick", rectangle);
                    panelBrick.Sides = CalcBrickBorders();
                    IList bricks = panelBrick.Bricks;
                    printInfo.UsePanelBrickDisableDrawing = true;
                    var rectangle1 = rectangle;
                    panelBrick.SeparableHorz = true;
                    foreach (PrintColumnInfo printColumnInfo in printInfo.Columns)
                    {
                        if (!printInfo.View.IsShowRowFooterCell(prevRowHandle, printColumnInfo.Column))
                        {
                            continue;
                        }

                        int num = printColumnInfo.Bounds.X + printInfo.Indent;
                        if (num < rectangle1.X)
                        {
                            rectangle.Width = printColumnInfo.Bounds.Width - (rectangle1.X - num);
                            rectangle.X = rectangle1.X;
                        }
                        else
                        {
                            rectangle.X = num;
                            rectangle.Width = printColumnInfo.Bounds.Width;
                        }
                        rectangle.Y = printColumnInfo.RowIndex * groupFooterHeight + 1 + printInfo.Y;
                        rectangle.Height = printColumnInfo.RowCount * groupFooterHeight;
                        rectangle = new Rectangle(rectangle.X - rectangle1.X, rectangle.Y - rectangle1.Y, rectangle.Width, rectangle.Height);
                        ITextBrick textBrick = printInfo.DrawTextBrick(printInfo.Graph,
                            StringPainter.Default.RemoveFormat(printInfo.View.GetRowFooterCellText(prevRowHandle, printColumnInfo.Column), true), rectangle);
                        DictionaryEntry rowSummaryItem = printInfo.View.GetRowSummaryItem(prevRowHandle, printColumnInfo.Column);
                        var groupSummaryItem = rowSummaryItem.Key as GridGroupSummaryItem;
                        if (groupSummaryItem != null)
                        {
                            textBrick.TextValue = rowSummaryItem.Value;
                            textBrick.TextValueFormatString = groupSummaryItem.DisplayFormat;
                            ((TextBrick)textBrick).XlsxFormatString = FormatInfoToXlsxFormatString(printColumnInfo.Column.DisplayFormat); // It's a place where the magic happens
                        }
                        textBrick.Sides = CalcBrickBorders();
                        bricks.Add(textBrick);
                    }
                    printInfo.UsePanelBrickDisableDrawing = false;
                    printInfo.Y = printInfo.Y + (groupFooterHeight * printInfo.RowLineCount + 2);
                }
                prevRowHandle = printInfo.View.GetParentRowHandle(prevRowHandle);
                --level;
            }
        }

        private bool ColumnHasSummary(GridColumn column)
        {
            return column.Summary.Count > 0 && column.Summary.ActiveCount > 0;
        }

        private GridSummaryItem GetSummaryActiveItem(GridColumnSummaryItemCollection summary, int index)
        {
            if (index >= summary.ActiveCount)
            {
                return null;
            }

            int num = 0;
            for (int i = 0; i < summary.Count; ++i)
            {
                if (summary[i].SummaryType != SummaryItemType.None && index == num++)
                {
                    return summary[i];
                }
            }

            return null;
        }

        private BorderSide CalcBrickBorders()
        {
            var borderSide = BorderSide.None;
            if (printInfo.View.OptionsPrint.PrintHorzLines)
            {
                borderSide |= BorderSide.Top | BorderSide.Bottom;
            }
            if (printInfo.View.OptionsPrint.PrintVertLines)
            {
                borderSide |= BorderSide.Left | BorderSide.Right;
            }
            return borderSide;
        }

        #endregion

        /// <summary>
        /// Editor, "донастраивающий" ячейку при экспорте в Excel.
        /// </summary>
        /// <remarks>Этот класс нужен только здесь, поэтому сделал его nested, незачем
        /// показывать его наружу</remarks>
        private sealed class RepositoryItemTextBrickBuilder : RepositoryItemTextEdit
        {
            /// <summary>
            /// Делегат, осуществляющий "донастройку" ячейки
            /// </summary>
            private readonly Action<TextBrick> textBrickSetup;

            public RepositoryItemTextBrickBuilder(Action<TextBrick> textBrickSetup)
            {
                this.textBrickSetup = textBrickSetup;
            }

            public override IVisualBrick GetBrick(PrintCellHelperInfo info)
            {
                var brick = base.GetBrick(info);

                var textBrick = brick as TextBrick;
                if (textBrick != null && textBrickSetup != null)
                {
                    textBrickSetup(textBrick);
                }

                return brick;
            }
        }
    }
}
