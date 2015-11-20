using System;
using System.Text;
using System.Collections.Generic;


namespace Resto.Framework.Common.Print.VirtualTape.PostProcess
{
    /// <summary>
    /// Подпроцессор обрабатываюший ленту по умолчанию
    /// </summary>
    public class DefaultTapePostProcessor : BaseTapePostProcessor
    {
        /// <summary>
        /// Обработать ленту и вернуть форматированную понятную для соответствующего принтера строку 
        /// </summary>        
        /// <param name="tape">Обрабатываемая лента</param>
        /// <returns>Сформированная для отправки принтеру строка</returns>
        public override string Process(ITape tape)        
        {
            return GetFormattedText(tape);
        }
        /// <summary>
        /// Форматировать ленту 
        /// </summary>
        /// <param name="tape">Лента</param>
        /// <returns>Форматированная строка</returns>
        private string GetFormattedText(ITape tape)
        {
            var lines = tape.GetLines();
            var sb = new StringBuilder(GetFormattedTextLength(tape.TotalLength, lines));

            sb.Append(StartEsc);
            if (base.RingBell && tape.Fonts.Bell != null && tape.Fonts.Bell.ConvertToBell != null)
            {
                sb.Append(tape.Fonts.Bell.ConvertToBell(base.BellPin));
            }

            return HasLinesParams ? FormatTextByLines(lines, sb) : FormatTextNormal(lines, sb);
        }
        /// <summary>
        /// Подсчитать длину форматированного текста
        /// </summary>
        /// <param name="tapeLength">Общая длина линии</param>
        /// <param name="lines">Набор линии</param>
        /// <returns>Длина текста в символах</returns>
        private int GetFormattedTextLength(int tapeLength, ICollection<string> lines)
        {
            return tapeLength + StartEsc.Length + Environment.NewLine.Length * lines.Count +
                   PagecutEsc.Length +
                   (HasLinesParams
                        ? (EmptyLinesEsc.Length + 1) * (lines.Count / LinesOnPageParam + 1)
                        : 0);
        }
        /// <summary>
        /// Простое форматирование текста
        /// </summary>
        /// <param name="lines">Набор линий</param>
        /// <param name="sb"></param>
        /// <returns>Форматированная строка</returns>
        private string FormatTextNormal(List<string> lines, StringBuilder sb)
        {
            lines.ForEach(line => sb.AppendLine(line));
            if (base.UsePageEsc && lines.Count > 0)
                sb.Append(PagecutEsc);

            return sb.ToString();
        }
        /// <summary>
        /// Форматировать по линиям с разбивая на страницы
        /// </summary>
        /// <param name="lines">Набор линий</param>
        /// <param name="sb"></param>
        /// <returns>Форматированная строка</returns>
        private string FormatTextByLines(IList<string> lines, StringBuilder sb)
        {
            var i = 0;
            while (i < lines.Count)
            {
                // Освобождаем бумагу на новой странице
                if (i > 0 && base.UsePageEsc)
                {
                    sb.Append(PagecutEsc);
                }

                // Пустые строки сверху
                var emptyLines = EmptyLinesParam;
                if (emptyLines > 0)
                {
                    sb.Append(EmptyLinesEsc);
                    sb.Append((char)emptyLines);
                }

                // Строки
                var linesOnPage = LinesOnPageParam;
                for (var j = 0; j < linesOnPage - emptyLines; ++j)
                {
                    sb.Append(lines[i++]);

                    // Если вдруг строки закончились, прерываем цикл
                    if (i >= lines.Count)
                    {
                        if (base.UsePageEsc)
                            sb.Append(PagecutEsc);
                        break;
                    }
                    sb.Append('\n');
                }
            }

            return sb.ToString();
        }
      
    }

}
