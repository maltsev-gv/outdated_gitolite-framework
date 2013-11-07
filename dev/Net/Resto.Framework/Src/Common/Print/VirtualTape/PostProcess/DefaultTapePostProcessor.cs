using System;
using System.Text;
using System.Collections.Generic;
using Resto.Framework.Common;


namespace Resto.CashServer.Agent.Print.VirtualTape
{
    /// <summary>
    /// Подпроцессор обрабатываюший ленту по умолчанию
    /// </summary>
    public class DefaultTapePostProcessor : BaseTapePostProcessor
    {
        public DefaultTapePostProcessor()
            : base()
        {

        }        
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
            var lines = tape.GetLines().ProcessEach(PrepareForPrinting);
            var sb = new StringBuilder(GetFormattedTextLength(tape.TotalLength, lines));

            sb.Append(base.StartEsc);            
            if (base.RingBell)
            {
                sb.Append(base.BellEsc);
            }

            return base.HasLinesParams ? FormatTextByLines(lines, sb) : FormatTextNormal(lines, sb);
        }
        /// <summary>
        /// Подсчитать длину форматированного текста
        /// </summary>
        /// <param name="tapeLength">Общая длина линии</param>
        /// <param name="lines">Набор линии</param>
        /// <returns>Длина текста в символах</returns>
        private int GetFormattedTextLength(int tapeLength, ICollection<string> lines)
        {
            return tapeLength + base.StartEsc.Length + Environment.NewLine.Length * lines.Count +
                   base.PagecutEsc.Length +
                   (base.HasLinesParams
                        ? (base.EmptyLinesEsc.Length + 1) * (lines.Count / base.LinesOnPageParam + 1)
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
                sb.Append(base.PagecutEsc);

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
            int i = 0;
            while (i < lines.Count)
            {
                // Освобождаем бумагу на новой странице
                if (i > 0 && base.UsePageEsc)
                {
                    sb.Append(base.PagecutEsc);
                }

                // Пустые строки сверху
                int emptyLines = base.EmptyLinesParam;
                if (emptyLines > 0)
                {
                    sb.Append(base.EmptyLinesEsc);
                    sb.Append((char)emptyLines);
                }

                // Строки
                int linesOnPage = base.LinesOnPageParam;
                for (int j = 0; j < linesOnPage - emptyLines; ++j)
                {
                    sb.Append(lines[i++]);

                    // Если вдруг строки закончились, прерываем цикл
                    if (i >= lines.Count)
                    {
                        if (base.UsePageEsc)
                            sb.Append(base.PagecutEsc);
                        break;
                    }
                    sb.Append('\n');
                }
            }

            return sb.ToString();
        }
      
    }

}
