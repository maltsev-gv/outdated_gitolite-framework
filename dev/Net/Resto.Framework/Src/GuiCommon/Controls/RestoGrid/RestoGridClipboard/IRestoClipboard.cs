using System;
using System.Collections.Generic;
using System.Text;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Интерфейс работы с буфером обмена. 
    /// Для того, чтобы данные могли храниться в произвольном формате(XML, CSV,...)
    /// необходимо реализовать этот интерфейс для заданного формата(реализация по умолчанию
    /// использует формат XML)
    /// </summary>
    public interface IRestoClipboard
    {
        /// <summary>
        /// Метод, осуществляющий копирование в буфер данных
        /// из класса RestoClipboardData
        /// </summary>
        /// <param name="data">Данные, предназначенные для помещения в буфер обмена</param>
        void CopyToClipboard(RestoClipboardData data);
        /// <summary>
        /// Метод, "вытаскивающий" объект класса RestoClipboardData из
        /// буфера обмена
        /// </summary>
        /// <returns> 
        /// </returns>
        RestoClipboardData LoadFromClipboard();
    }
}
