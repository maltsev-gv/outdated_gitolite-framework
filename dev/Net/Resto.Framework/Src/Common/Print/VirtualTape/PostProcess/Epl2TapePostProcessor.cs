using System;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using Resto.Framework.Common;

using Debug = System.Diagnostics.Debug;

namespace Resto.CashServer.Agent.Print.VirtualTape
{    
    /// <summary>
    /// Постпроцессор ленты преобразующий строки ленты в команды Epl2
    /// </summary>
    public class Epl2TapePostProcessor : BaseTapePostProcessor
    {
        /// <summary>
        /// Вернуть ширину закрашиваемой полосы штрихкода в точках
        /// </summary>
        // TODO: выбрать наилучшую ширину исходя их размеров этикетки (см CalcEan13BarWidth)
        public int NarrowBarWidth { get; set; }
        /// <summary>
        /// Вернуть высоту штрихкода в точках
        /// </summary>
        public int BarCodeHeight { get; set; }
        /// <summary>
        /// Вернуть/установить высоту символов малого шрифта
        /// </summary>
        public int Font0Height { get; set; }
        /// <summary>
        /// Вернуть/установить высоту символов среднего шрифта
        /// </summary>
        public int Font1Height { get; set; }
        /// <summary>
        /// Вернуть/установить высоту символов крупного шрифта
        /// </summary>
        public int Font2Height { get; set; }
        /// <summary>
        /// Вернуть/установить высоту межстрочного интервала 
        /// </summary>
        public int InterLineSpace { get; set; }
        /// <summary>
        /// Вернуть\установить ширину этикетки в точках 
        /// </summary>
        public int LabelWidth { get; set; }
        /// <summary>
        /// Вернуть\установить высоту этикетки в точках 
        /// </summary>
        public int LabelHeight { get; set; }
        /// <summary>
        /// Вернуть\установить отступ горизонтальный этикетки в точках 
        /// </summary>
        public int LabelMarginHor { get; set; }
        /// <summary>
        /// Вернуть\установить отступ вертикальный этикетки в точках 
        /// </summary>
        public int LabelMarginVert { get; set; }

        /// <summary>
        /// Вернуть/установить текущую ленту
        /// </summary>
        /// <remarks>Инициализируется в <see cref="M:Process"/></remarks>
        private ITape Tape { get; set; }

        public Epl2TapePostProcessor()
            : base()
        {
            NarrowBarWidth = 2;                        
            Font0Height = 16;
            Font1Height = 20;
            Font2Height = 24;
            //this.InterLineSpace = 2;
        }
        
        /// <summary>
        /// Обработать ленту и вернуть форматированную понятную для данного принтера строку 
        /// </summary>
        /// <param name="tape">Обрабатываемая лента</param>
        /// <returns>Сформированная для отправки принтеру строка</returns>
        public override string Process(ITape tape)
        {
            BarCodeHeight = Math.Max(LabelHeight / 4,100);
            
            Debug.Assert(tape != null);
            // Сохраним ленту 
            Tape = tape;

            var eplBuilder = new List<byte>(128);            
            var asciiEncoder = Encoding.ASCII;

            // Готовимся к рисованию этикетки
            // - Отчишаем графический буфер принтера 
            eplBuilder.AddRange(asciiEncoder.GetBytes("\nN\n"));

            // - Устанавливаем необходимую кодировку (windows-1251)
            eplBuilder.AddRange(asciiEncoder.GetBytes("I8,C\n"));
                          
            // Собираем информацию о строках
            // общая высота всех без учета межстрочного интервала 
            int commonTextHeight = 0, commonBarHeight = 0, maxCommonTextHeight = 0;
            var tapeLines = tape.GetLines().ProcessEach(PrepareForPrinting);
            var lineInfos = new List<LineInfo>(tapeLines.Count);
            var defaultSpanType = 0;
            foreach(var tapeLine in tapeLines)
            {                                
                var lineInfo = new LineInfo(BreakLine(tapeLine, defaultSpanType));
                if (lineInfo.Spans.Count > 0)
                {
                    defaultSpanType = lineInfo.Spans[0].SpanType;
                }
                lineInfos.Add(lineInfo);                
                if(lineInfo.IsHasBarCode == false)
                    commonTextHeight += lineInfo.Height;
                else 
                    commonBarHeight += lineInfo.Height;
                if (lineInfo.IsHasPageCut)
                {
                    maxCommonTextHeight = Math.Max(maxCommonTextHeight, commonTextHeight);
                    commonTextHeight = 0;
                    commonBarHeight = 0;
                }
            }
            maxCommonTextHeight = Math.Max(maxCommonTextHeight, commonTextHeight);

            // Обрабатываем полученные строки 
            // Исходим из того что все строки помещаются в этикетку.
            var freeLabelHeight = this.LabelHeight - commonBarHeight;
            //Debug.Assert(commonTextHeight <= freeLabelHeight);            

            // Расширяем высоту текста если текст умещается в пределах одной этикетки
            if (maxCommonTextHeight <= freeLabelHeight)
            {                 
                for (var index = 0; index < lineInfos.Count; index++)
                {
                    LineInfo line = lineInfos[index];

                    // Увеличиваем пропорционально высоту каждой линии стараясь полностью
                    // заполнить высоту этикетки. Пропускаем линии содержащие штрихкод
                    if (line.IsHasBarCode == false)
                        line.Height = (int) ((line.Height*(double) freeLabelHeight)/maxCommonTextHeight);
                }
            }

            // Создаем комманды для принтера теперь
            // Текущая верхняя координата линии
            var linePos = 0;
            for (var index = 0; index < lineInfos.Count; index++)
            {
                var line = lineInfos[index];            
                linePos += ProcessLine(line, linePos, eplBuilder);
                if (line.IsHasPageCut)
                {
                    linePos = 0;
                }
            }            
/*#if DEBUG
          // нарисуем рамку по периметру этикетки 
          eplBuilder.AddRange(asciiEncoder.GetBytes(String.Format(
                            "X0,0,1,{0},{1}\n",
                            this.LabelWidth - 1,this.LabelHeight - 1)));
#endif // DEBUG
 * */

            // Добавляем команду печати этикетки (1 копию)
            eplBuilder.AddRange(asciiEncoder.GetBytes("P1\n"));

            // конвертим в кодировку понятную принтеру 866 - Cyrillic (DOS)             
            return Encoding.GetEncoding(866).GetString(eplBuilder.ToArray());
        }
        /// <summary>
        /// Вернуть высоту шрифта по его индексу
        /// </summary>
        /// <param name="fontIndex">Индекс шрифта (0,1,2,3)</param>
        /// <returns>Высота шрифта в точках</returns>
        protected int GetSpanHeight(int fontIndex)
        {
            switch (fontIndex)
            {
                case 1:
                    return Font1Height;
                case 2:
                    return Font2Height;
                case 3:
                    return BarCodeHeight;
                case 4:
                    return BarCodeHeight;
                default:
                    return Font0Height;
            }
        }
        
        /// <summary>
        /// Вернуть очередную esc-последовательность в линии
        /// </summary>
        /// <param name="line">Обрабатываемая линия</param>
        /// <param name="startFrom">искать последовательность с позиции</param>
        /// <returns></returns>
        protected virtual string GetNextEscToken(string line, int startFrom)
        {
            // TODO: переделать с учетом того что Esc-код может быть строкой а не символом ?!
            return line[startFrom].ToString();
        }


        /// <summary>
        /// Разбить линию на интервалы
        /// </summary>        
        /// <param name="line">Разбиваемая линия</param>
        /// <param name="defaultSpanType">Тип интервала по умолчанию</param>
        /// <returns>Список полученных интервалов линии</returns>
        private List<LineSpan> BreakLine(string line, int defaultSpanType)
        {
            Debug.Assert(line != null);            
            // Разбиваем строку на интервалы 
            // Интервал это текст с соответсвующим шрифтом или штрихкод
            
            var spans = new List<LineSpan>();
            var prevSpanType = 0;
            var currSpanType = -1;
            if (((defaultSpanType == 0) || (defaultSpanType == 1)) || (defaultSpanType == 2))
            {
                prevSpanType = defaultSpanType;
            }

            // Двигаемся по строке в поисках esc-последовательности                        
            var fonts = this.Tape.Fonts;
            var index = 0;
            var spanText = new StringBuilder();            
            while (index < line.Length)
            {
                // Находим начало интервала                                
                string symbol = GetNextEscToken(line,index);
                if (symbol == fonts.Font0.Esc)
                {
                    currSpanType = 0;
                }
                else if (symbol == fonts.Font1.Esc)
                {
                    currSpanType = 1;
                }
                else if (symbol == fonts.Font2.Esc)
                {
                    currSpanType = 2;
                }
                else if (symbol == fonts.BarCode.Esc)
                {
                    currSpanType = 3;
                }
                else if (symbol == fonts.QRCode.Esc)
                {
                    currSpanType = 4;
                }
                else if (symbol == PagecutEsc)
                {
                    currSpanType = 5;
                }
                // TODO: учесть что бывает еще EmptyLinesEsc 
                else if (symbol == fonts.BarCode.EndEsc ||
                            symbol == PagecutEsc ||
                            symbol == StartEsc ||
                            symbol == BellEsc)
                {
                    ; // пропускаем этот тип esc-кода 
                }
                else
                {
                    // Если не один из перечисленных значит это просто текст
                    currSpanType = -1;
                    spanText.Append(symbol);
                }
                index += symbol.Length; 
                // Если тип интервала сменился то запоминаем предыдущий
                if (currSpanType != -1 && currSpanType != prevSpanType)
                {
                    // запоминаем предыдущий интервала если он не пустой 
                    if (spanText.Length > 0 || prevSpanType == 5)
                    {
                        spans.Add(new LineSpan(prevSpanType, GetSpanHeight(prevSpanType), spanText.ToString()));
                    }
                    prevSpanType = currSpanType;
                    spanText.Remove(0, spanText.Length);
                }
            }
            // Запоминаем последний интервала
            if (spanText.Length > 0 || prevSpanType == 5)
            {
                spans.Add(new LineSpan(prevSpanType, GetSpanHeight(prevSpanType), spanText.ToString()));
            }
            return spans;
        }
        private int ProcessLine(LineInfo line, int linePos, List<byte> eplBuilder)
        {            
            // Добавляем команды печати текста или штрихкода
            int leftPos = LabelMarginHor; // координата начала прорисовки текста
            int topPos = 0; // координата начала прорисовки текста           
            int maxSpanHeight = line.MaxSpanHeight;

            // Проверяем можно ли растянуть по вертикали текст и корректируем максимальную высоту интервала 
            int vertMultiply = line.IsHasBarCode == false ? ((maxSpanHeight > 0) ? (line.Height / maxSpanHeight) : 1) : 1;
            vertMultiply = (vertMultiply <= 0) ? 1 : vertMultiply;
            maxSpanHeight *= vertMultiply;

            //maxSpanHeight *= (line.IsHasBarCode == false && (line.Height / maxSpanHeight >= 2)) ? 2 : 1;

            Encoding win1251Encoder = Encoding.GetEncoding("windows-1251");
            Encoding asciiEncoding = Encoding.ASCII;
            CultureInfo formatCulture = CultureInfo.InvariantCulture;
            string printCmd;
            foreach (LineSpan span in line.Spans)
            {                
                // Считаем координату вывода текста форматируя относительно самого большого шрифта
                // Выравниваем по вертикали относительно верхней границы линии
                //topPos = linePos + maxSpanHeight - span.Height;                
                
                int spanHeight = span.Height;

                // Смотрим позволяет ли высота линии растянуть вертикально текст в 2 раза 
                // если да то учитываем это при расчете верхней точки
                vertMultiply = span.IsBarCodeSpan == false?(line.Height / spanHeight):1;
                vertMultiply = (vertMultiply <= 0) ? 1 : vertMultiply;

                // Выравниваем по вертикали относительно середины линии                
                topPos = this.LabelMarginVert + linePos + (line.Height + maxSpanHeight) / 2 - // spanHeight;                            
                                                                       (spanHeight * vertMultiply);
                    

                // Добавляем соответствующую команду печати                
                if (span.IsBarCodeSpan)
                {
                    // Подсчитать ширину штрихкода и отцентрировать его 
                    int barCodeWidth = CalcEan13BarCodeWidth(span.Data, this.NarrowBarWidth);
                    leftPos = this.LabelWidth / 2 - barCodeWidth / 2;

                    // Добавляем штрихкод (EAN13)                    
                    printCmd = String.Format(formatCulture,
                                    "B{0},{1},0,E30,{2},0,{3},B,\"{4}\"\n",
                                    leftPos, topPos, this.NarrowBarWidth,
                                    // Так как в мы выводим штрихкод (EAN-13) вместе с текстом то 
                                    // получается что высота штрихкода чуть выше заданной так как текст 
                                    // рисуется утопленным в штрихкод. и торчит его часть.                 
                                    // 7 - баров(narrow) на символ
                                    // *1.6 - среднее отношение ширины символа к высоте шрифтов Epl2
                                    // /2   - выпирает примерно половина символа                             
                                    spanHeight - (int)(((7.0 * (double)this.NarrowBarWidth) * 1.6) / 2.0), 
                                    span.Data);
                    eplBuilder.AddRange(asciiEncoding.GetBytes(printCmd));

//#if DEBUG
//                    // Нарисуем рамку вокруг штрихкода для теста 
//                    printCmd = String.Format(formatCulture,"X{0},{1},2,{2},{3}\n",
//                                   leftPos, topPos, leftPos + barCodeWidth, topPos + spanHeight);
//                    eplBuilder.AddRange(asciiEncoding.GetBytes(printCmd));
//#endif // DEBUG
                    
                }
                else if (span.IsQrCodeSpan)
                {
                    // Добавляем 2D-штрихкод (QR)
                    printCmd = String.Format(formatCulture,
                                    "b{0},{1},Q{2}\n",
                                    leftPos, topPos, span.Data);
                    eplBuilder.AddRange(asciiEncoding.GetBytes(printCmd));
                }
                else
                {
                    // Добавляем текст 
                    printCmd = String.Format(formatCulture, "A{0},{1},0,{2},1,{3},N,\"",
                                            leftPos, topPos, span.Epl2Font,                                            
                                            vertMultiply
                                            );
                    eplBuilder.AddRange(asciiEncoding.GetBytes(printCmd));
                    
                    // Удаляем пробельные символы в конце 
                    string spanText = span.Data.TrimEnd(new char[] {' ', '\t'});

                    // меняем \ на \\ 
                    spanText = spanText.Replace("\\", "\\\\");                    

                    // меняем " на \"
                    spanText = spanText.Replace("\"", "\\\"");
                    
                    eplBuilder.AddRange(win1251Encoder.GetBytes(spanText));
                    eplBuilder.AddRange(asciiEncoding.GetBytes("\"\n"));
                }

                // Сдвигаем левую позицию прорисовки текста
                // не используется пока 
                //leftPos += GetFontWidth(this.Tape,span.SpanType) * span.Data.Length;
            }

//#if DEBUG
//            printCmd = String.Format(formatCulture, "X{0},{1},1,{2},{3}\n",
//                                   0, linePos, this.LabelWidth - 1, linePos + line.Height);
//            eplBuilder.AddRange(asciiEncoding.GetBytes(printCmd));
//#endif  // DEBUG
            if (line.IsHasPageCut)
            {
                eplBuilder.AddRange(asciiEncoding.GetBytes("P1\n"));
                eplBuilder.AddRange(asciiEncoding.GetBytes("\nN\n"));
            }
            return line.Height;
        }               
               
        /// <summary>
        /// Подсчитать ширину штрихкода в точках
        /// </summary>
        /// <param name="code"></param>
        /// <param name="narrowWidth">Ширина узкого бара</param>
        /// <returns></returns>
        private int CalcEan13BarCodeWidth(string code, int narrowWidth)
        {
            Debug.Assert(code.Length == 13);
            // 7 один символ представляется 4 модулями. суммарная ширина которых = 7 узким полоскам 
            // 3 количество модулей левого сепаратора
            // 3 количество модулей правого сепаратора
            // 5 количество модулей центрального сепаратора
            return ((code.Length * 7) + (3 + 3 + 5)) * narrowWidth;            
        }
        
        /// <summary>
        /// Структура содержит информацию об интервале линии 
        /// Интервал линии это часть текста отображаемая соответсвующим шрифтом
        /// </summary>
        private class LineSpan
        {
            public LineSpan(int spanType,int spanHeight,string spanData)
            {
                this.spanType = spanType;
                this.spanHeight = spanHeight;
                this.spanData = spanData;
                if (spanType == 4) //QR код - корректировать высоту
                {
                    string delim = ",";
                    string size = spanData.Split(delim.ToCharArray(), 4).Select(x => x.Trim()).FirstOrDefault(y => y.StartsWith("s"));
                    int val;
                    if (!string.IsNullOrEmpty(size) && Int32.TryParse(size.Substring(1), out val) && val > 4)
                        this.spanHeight = (spanHeight * val) / 4;
                }
            }
            /// <summary>
            /// Вернуть тип интревала (0-2 номер шрифта,3 - штрихкод)
            /// </summary>
            public int SpanType
            {
                get { return spanType; }
            }
            /// <summary>
            /// Вернуть высоту данного интервала 
            /// </summary>
            public int Height
            {
                get { return spanHeight; }
            }
            /// <summary>
            /// Вернуть текст интревала или значение штрихкода (для spanType = 3&4)
            /// </summary>
            public string Data
            {
                get { return spanData; }
            }
            /// <summary>
            /// Возвращает номер шрифта в нотации Epl2
            /// </summary>                        
            public int Epl2Font
            {
                get { return spanType + 1 + 1; }
            }
            /// <summary>
            /// Определить является ли интервал штрихкодом
            /// </summary>
            public bool IsBarCodeSpan
            {
                get { return spanType == 3; }
            }
            /// <summary>
            /// Определить является ли интервал 2D-штрихкодом
            /// </summary>
            public bool IsQrCodeSpan
            {
                get { return spanType == 4; }
            }
            /// <summary>
            /// Определить является ли интервал отрезкой страницы
            /// </summary>
            public bool IsPageCutCodeSpan
            {
                get { return spanType == 5; }
            }
            public override string ToString()
            {
                return spanType + ":" + spanData;
            }
            readonly int spanType; // 0 - font0, 1 - font1, 2 - font2, 3 - barCode, 4 - 2D barCode
            readonly int spanHeight;
            readonly string spanData; // строка для текста или штрихкод
        }

        /// <summary>
        /// Структура хранящая информацию о ее интервалах и высоту линии 
        /// </summary>
        private class LineInfo
        {
            public LineInfo(List<LineSpan> spans)
            {
                this.spans = spans;
                this.height = -1;
            }
            /// <summary>
            /// Вернуть набор интервалов линии
            /// </summary>
            public List<LineSpan> Spans
            {
                get { return spans; }
            }
                
            /// <summary>
            /// Вернуть высоту линии
            /// </summary>
            public int Height 
            {
                get {
                    // Если высота линии не установлена то выбираем максимальную высоту интревала
                    if (height == -1)
                    {                       
                        height = MaxSpanHeight;
                    }
                    return height;
                }
                set
                {
                    height = value;
                }
            }

            /// <summary>
            /// Вернуть высоту в точках самого высого интервала 
            /// </summary>
            public int MaxSpanHeight            
            {
                get 
                {
                    if (spans != null && spans.Count > 0)
                        return spans.Max(span => span.Height);
                    return 0;
                }
            }

            /// <summary>
            /// Вернуть значение говорящее о том что содержит ли линия штрихкод или нет
            /// </summary>
            public bool IsHasBarCode
            {
                get 
                {                    
                    return (spans != null) && (spans.Find(span => span.IsBarCodeSpan || span.IsQrCodeSpan) != null);
                }
            }

            public bool IsHasPageCut
            {
                get
                {
                    return (spans != null && spans.Count > 0) && (spans.Find(span => span.IsPageCutCodeSpan) != null);
                }
            }

            private List<LineSpan> spans;
            private int height;
        }

     }
}
