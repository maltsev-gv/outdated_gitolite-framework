using System.Text.RegularExpressions;

namespace Resto.Framework.Common.BarCode
{
    /// <summary>
    /// Линейный штрих-код
    /// </summary>
    public abstract class LinearBarCode : BarCode
    {
        #region Members

        /// <summary>
        /// ШТРИХ-КОД
        /// </summary>
        private string data;

        /// <summary>
        /// Высота штрих-кода
        /// </summary>
        public int Height { get; set; }

        /// <summary>
        /// Ширина штрих-кода
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// Выравнивание штрих-кода
        /// </summary>
        public int Alingnment { get; set; }

        /// <summary>
        /// Позиция штрих-кода
        /// </summary>
        public int TextPosition { get; set; }

        #endregion

        #region Constructor

        protected LinearBarCode()
        {
        }

        #endregion

        #region Properties

        public string Data
        {
            get { return IsValid ? (data ?? string.Empty) : string.Empty; }
        }

        /// <summary>
        /// Данные без контрольной суммы
        /// </summary>
        public abstract string DataWithoutControlSum { get; }

        /// <summary>
        /// Длина штрих-кода
        /// </summary>
        protected abstract int DataLength { get; }

        /// <summary>
        /// Регулярное выражение для проверки штрих-кода
        /// </summary>
        protected virtual string RegularExpression
        {
            get { return null; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Устанавливаем данные для линейного кода
        /// </summary>
        /// <param name="data"></param>
        internal void SetData(string data)
        {
            if (ValidateData(data))
            {
                this.data = data;
            }
        }

        /// <summary>
        /// Проверяем данные штрих-кода
        /// </summary>
        private bool ValidateData(string dataToValid)
        {
            isValid = dataToValid != null && dataToValid.Length == DataLength &&
                      (RegularExpression == null || Regex.IsMatch(dataToValid, RegularExpression));

            return isValid;
        }

        #endregion

        public override string ToString()
        {
            return Data;
        }
    }
}
