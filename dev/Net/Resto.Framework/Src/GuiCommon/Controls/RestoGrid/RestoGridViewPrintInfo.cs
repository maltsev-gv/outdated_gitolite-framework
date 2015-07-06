using System.Drawing;
using System.Globalization;
using DevExpress.Data.Mask;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Printing;
using DevExpress.XtraPrinting;
using JetBrains.Annotations;
using Resto.Framework.Common;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Наследник GridViewPrintInfo, обеспечивающий дополнительную обработку ячеек при экспорте в Excel.
    /// </summary>
    /// <remarks>
    /// В настоящий момент используется для двух случаев:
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
    /// </remarks>
    internal class RestoGridViewPrintInfo : GridViewPrintInfo
    {
        /// <summary>
        /// Культура, используемая для форматирования чисел
        /// </summary>
        private static readonly CultureInfo XlsFormattingCulture = new CultureInfo("en-US", false);

        public RestoGridViewPrintInfo(PrintInfoArgs args)
            : base(args)
        {
        }

        /// <summary>
        /// При экспорте ячейки грида проверяем, нужно ли ей задавать особое форматирование,
        /// и если нужно - назначаем соответствующий Editor, обеспечивающий корректный экспорт
        /// </summary>
        protected override void PrintRowCell(int rowHandle, GridCellInfo cell, Rectangle r)
        {
            var defaultEditor = cell.Editor; // запоминаем перед экспортом Editor по умолчанию
            try
            {
                // назначаем альтернативный Editor, если нужно
                cell.Editor = GetCustomEditor(cell.Column.DisplayFormat, cell.Editor);

                base.PrintRowCell(rowHandle, cell, r);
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
            if (!(defaultEditor is RepositoryItemTextEdit))
            {
                return defaultEditor;
            }

            RepositoryItem result = null;

            if (formatInfo.FormatType == FormatType.Numeric)
            {
                // По умолчанию при экспорте в Excel числам выставляется точность два знака после запятой.
                // Поэтому для полей с форматом "n2" и "f2" ничего делать не нужно - поведение по умолчанию
                // подходит. Для других форматов полей задаём формат экспорта принудительно.
                if (formatInfo.FormatString.NotIn("n2", "f2"))
                {
                    result = new RepositoryItemTextBrickBuilder(textBrick =>
                        textBrick.XlsxFormatString = NumericFormatter.Expand(formatInfo.FormatString, XlsFormattingCulture));
                }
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
        /// Editor, "донастраивающий" ячейку при экспорте в Excel.
        /// </summary>
        /// <remarks>Этот класс нужен только здесь, поэтому сделал его nested, незачем
        /// показывать его наружу</remarks>
        private sealed class RepositoryItemTextBrickBuilder : RepositoryItemTextEdit
        {
            /// <summary>
            /// Делегат, осуществляющий "донастройку" ячейки
            /// </summary>
            private readonly Action1<TextBrick> textBrickSetup;

            public RepositoryItemTextBrickBuilder(Action1<TextBrick> textBrickSetup)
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