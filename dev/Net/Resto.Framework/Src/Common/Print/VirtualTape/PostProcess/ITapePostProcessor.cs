namespace Resto.Framework.Common.Print.VirtualTape.PostProcess
{  
    /// <summary>
    /// Базовый интерфейс для всех постобработчиков ленты печати.
    /// </summary>
    /// <remarks>Данный интерфейс введен для того чтобы иметь возможность проводить \
    /// дополнительную обработку ленты ITape</remarks>
    /// <see cref="DefaultTapePostProcessor"/>
    /// <see cref="Epl2TapePostProcessor"/>
    public interface ITapePostProcessor
    {
        /// <summary>
        /// Установить/получить значение говорящее о том что необходимо 
        /// добавить в результат команду звонка 
        /// </summary>
        bool RingBell { get; set; }

        /// <summary>
        /// Номер пина принтера, на который следует подать команду звонка
        /// Используется, только если RingBell установлен в true
        /// </summary>
        byte BellPin { get; set; }

        /// <summary>
        /// Установить/получить значение говорящее о том что необходимо 
        /// добавить в результат Esc-последовательности 
        /// </summary>
        bool UsePageEsc { get; set; }

        /// <summary>
        /// Обработать ленту и вернуть форматированную понятную для соответствующего принтера строку 
        /// </summary>        
        /// <param name="tape">Обрабатываемая лента</param>
        /// <returns>Сформированная для отправки принтеру строка</returns>
        string Process(ITape tape);
    }
}
