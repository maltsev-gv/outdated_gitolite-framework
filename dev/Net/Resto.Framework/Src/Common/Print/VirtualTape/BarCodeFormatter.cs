namespace Resto.CashServer.Agent.Print.VirtualTape
{
    /// <summary>
    /// Класс для форматирования штрих-кода в ITape
    /// </summary>
    public class BarCodeFormatter
    {
        public BarCodeFormatter(string begin, string end, bool needToPrint)
        {
            Begin = begin;
            End = end;
            NeedToPrint = needToPrint;
        }

        /// <summary>
        /// Данные, означающие начало штрих-кода
        /// </summary>
        public string Begin { get; private set; }

        /// <summary>
        /// Данные, означающие конец штрих-кода
        /// </summary>
        public string End { get; private set; }

        /// <summary>
        /// Нужно ли печатать штрих-код на данном устройстве
        /// </summary>
        public bool NeedToPrint { get; private set; }
    }
}
