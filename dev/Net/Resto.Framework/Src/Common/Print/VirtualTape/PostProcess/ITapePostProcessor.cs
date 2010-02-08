using System;

namespace Resto.CashServer.Agent.Print.VirtualTape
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
        /// Обработать ленту и вернуть форматированную понятную для соответствующего принтера строку 
        /// </summary>        
        /// <param name="tape">Обрабатываемая лента</param>
        /// <returns>Сформированная для отправки принтеру строка</returns>
        string Process(ITape tape);
    }
}
