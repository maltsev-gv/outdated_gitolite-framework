using System;
using System.Collections.Generic;
using System.Windows.Forms;

using DevExpress.XtraEditors.Mask;

namespace Resto.Framework.UI.Common
{
    public abstract class RestoTextEditBaseParser
    {
        protected const string groupSeparator = " ";
        protected const int groupSize = 3;

        private static readonly Dictionary<DataType, RestoTextEditBaseParser> parsers =
            new Dictionary<DataType, RestoTextEditBaseParser>();

        private bool allowNegativNumber = true;
        private bool allowNullForNumber = true;
        private decimal maxDecimalValue = 100000000;
        private decimal minDecimalValue = -100000000;
        //private DataType type;

        static RestoTextEditBaseParser()
        {
            parsers[DataType.Text] = new RestoTextEditTextParser();
            parsers[DataType.Amount] = new RestoTextEditAmountParser();
            parsers[DataType.Sum] = new RestoTextEditSumParser();
            parsers[DataType.Integer] = new RestoTextEditIntegerParser();
            parsers[DataType.Decimal] = new RestoTextEditDecimalParser();
            parsers[DataType.AmountSpecial] = new RestoTextEditAmountSpecialParser();
        }

        public static RestoTextEditBaseParser CreateParser(DataType type)
        {
            switch (type)
            {
                case DataType.Text:
                    return new RestoTextEditTextParser();
                case DataType.Amount:
                    return new RestoTextEditAmountParser();
                case DataType.Sum:
                    return new RestoTextEditSumParser(); ;
                case DataType.Integer:
                    return new RestoTextEditIntegerParser(); ;
                case DataType.Decimal:
                    return new RestoTextEditDecimalParser();                
                default:
                    return new RestoTextEditAmountSpecialParser();
            }
        }

        /// <summary>
        /// Количество чисел после запятой
        /// </summary>
        public abstract int DecimalDigits { get; }

        /// <summary>
        /// Тип данных
        /// </summary>
        public abstract DataType DataType { get; }

        public static Dictionary<DataType, RestoTextEditBaseParser> Parsers
        {
            get { return parsers; }
        }

        public decimal MaxDecimalValue
        {
            get { return maxDecimalValue; }
            set { maxDecimalValue = value; }
        }

        public decimal MinDecimalValue
        {
            get { return minDecimalValue; }
            set { minDecimalValue = value; }
        }

        public bool AllowNegativNumber
        {
            get { return allowNegativNumber; }
            set { allowNegativNumber = value; }
        }

        public bool AllowNullForNumber
        {
            get { return allowNullForNumber; }
            set { allowNullForNumber = value; }
        }

        /// <summary>
        /// Парсит текст с целью получения значения
        /// </summary>
        /// <param name="text">Текст для разбора</param>
        /// <returns>Результат (null если не валидный текст)</returns>
        public abstract object TextToValue(string text);

        /// <summary>
        /// Проверяет валидный ли текст
        /// </summary>
        /// <param name="Text">Текст для разбора</param>
        /// <returns>True если текст валидный, false в противном случае</returns>
        public abstract bool ValueIsValid(string Text);

        public abstract bool ValueIsValid(object value);

        /// <summary>
        /// Возвращает оьбект в нужном типе
        /// </summary>
        /// <param name="value">EditValue</param>
        /// <returns></returns>
        public object GetValue(object value)
        {
            if (value == null)
                return null;
            return GetValueInternal(value);
        }

        protected abstract object GetValueInternal(object value);

        /// <summary>
        /// Обрабатывает нажатие клавиши в текстовом поле
        /// </summary>
        /// <param name="e"></param>
        public abstract void KeyPressed(KeyPressEventArgs e);


        public string ShowValue(object value)
        {
            return ShowValue(false, value);
        }

        /// <summary>
        /// Форматирует текст для вывода в текстовом поле
        /// </summary>
        /// <param name="b"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public string ShowValue(bool b, object value)
        {
            if (value == null)
                return String.Empty;
            return ShowValueInternal(b, value);
        }

        protected abstract string ShowValueInternal(bool b, object value);

        public abstract void KeyDown(KeyEventArgs e);

        internal virtual MaskProperties GetMask()
        {
            return new MaskProperties();
        }
    }
}