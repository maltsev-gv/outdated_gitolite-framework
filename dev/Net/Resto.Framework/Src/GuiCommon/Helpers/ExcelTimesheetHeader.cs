namespace Resto.Framework.UI.Common.ExcelExport
{
    /// <summary>
    /// Представляет дополнительный заголовок листа Excel при экспорте табеля учета рабочего времени 
    /// для системы "Босс-Кадровик".
    /// </summary>
    public class ExcelTimesheetHeader
    {
        /// <summary>
        /// Поле заголовка "Подразделение".
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Поле заголовка "Год".
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Поле заголовка "Месяц".
        /// </summary>
        public int Month { get; set; }

        /// <summary>
        /// Поле заголовка "Кол-во сотрудников".
        /// </summary>
        public int EmployeeAmount { get; set; }
    }
}
