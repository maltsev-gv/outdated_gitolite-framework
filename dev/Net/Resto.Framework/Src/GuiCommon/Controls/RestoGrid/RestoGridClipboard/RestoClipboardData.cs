using System;
using System.Collections.Generic;
using System.Text;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс, реализующий представление данных
    /// в буфере обмена
    /// </summary>
    public class RestoClipboardData
    {
        private List<Dictionary<string, object>> dataSource =
            new List<Dictionary<string, object>>();

        /// <summary>
        /// Список данных, предназначенных для обмена.
        /// Каждый элемент списка - строка, предназначенная для копирования/вставки
        /// Словарь имеет формат вида: <Общее имя для данного поля в системе, значение этого поля>
        /// </summary>
        public List<Dictionary<string, object>> DataSource
        {
            get { return dataSource; }
            set { dataSource = value; }
        }

        private List<int> clipboardDataIndexes = new List<int>();

        public List<int> ClipboardDataIndexes
        {
            get { return clipboardDataIndexes; }
            set { clipboardDataIndexes = value; }
        }
    }
}
