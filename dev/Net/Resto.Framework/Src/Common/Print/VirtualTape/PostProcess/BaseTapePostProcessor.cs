using System;
using System.Text;


namespace Resto.CashServer.Agent.Print.VirtualTape
{
    /// <summary>
    /// Базовый класс для большинства подпроцессоров 
    /// </summary>
    /// <remarks>Набор свойств класса фактически повторяет свойства <see cref=PrinterDriver/></remarks>
    public abstract class BaseTapePostProcessor : ITapePostProcessor
    {
        protected BaseTapePostProcessor() 
        {                       
            Encoding ascii = Encoding.ASCII;            
            this.PagecutEsc = ascii.GetString(new byte[] { 0x6 });
            this.StartEsc = ascii.GetString(new byte[] { 0x7 });
            this.BellEsc = ascii.GetString(new byte[] { 0x8 });                             
        }

        /// <summary>
        /// Обработать ленту и вернуть форматированную понятную для соответствующего принтера строку 
        /// </summary>        
        /// <param name="tape">Обрабатываемая лента</param>
        /// <returns>Сформированная для отправки принтеру строка</returns>
        public abstract string Process(ITape tape);
        
        /// <summary>
        /// Установить/получить значение говорящее о том что необходимо 
        /// добавить в результат команду звонка 
        /// </summary>
        //bool ITapePostProcessor.RingBell { get; set; }
        public virtual bool RingBell { get; set; }
                
        /// <summary>
        /// Вернуть/установить esc-код обрыва страницы
        /// </summary>
        public string PagecutEsc { get; set; }
        /// <summary>
        /// Вернуть/установить esc-код начала печати 
        /// </summary>
        public string StartEsc { get; set; }
        /// <summary>
        /// Вернуть/установить esc-код звонка
        /// </summary>
        public string BellEsc { get; set; }       
       

        #region Перенос в DefaultTapeProcessor
#warning // TODO:перенести в DefaultTapeProcessor
        /// <summary>
        /// Вернуть/установить esc-код пустой линии 
        /// </summary>
        public string EmptyLinesEsc { get; set; }

        /// <summary>
        /// Вернуть/установить количество линий на странице
        /// </summary>
        public int LinesOnPageParam { get; set; }

        /// <summary>
        /// Вернуть/установить количество пустых линий
        /// </summary>
        public int EmptyLinesParam { get; set; }

        /// <summary>
        /// Вернуть/установить значение говорящее о том если ли пустые линии
        /// </summary>
        public bool HasLinesParams { get; set; }
#endregion Перенос в DefaultTapeProcessor
        
        /// <summary>
        /// Вернуть ширину символа шрифта по его индексу
        /// </summary>
        /// <param name="fontIndex">Индекс шрифта (0,1,2,3)</param>
        /// <returns>Ширина шрифта в точках</returns>
        //protected int GetFontWidth(ITape tape,int fontIndex)
        //{
        //    FontPack fonts = tape.Fonts;
        //    return (fontIndex == 1 ? fonts.Font1.Width :
        //                (fontIndex == 2 ? fonts.Font2.Width :
        //                    (fontIndex == 3 ? (fonts.BarCode.Width) :
        //                        fonts.Font0.Width)));

        //}
    }

}
