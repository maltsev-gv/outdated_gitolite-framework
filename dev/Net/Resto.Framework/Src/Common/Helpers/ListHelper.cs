using System;
using System.Collections.Generic;

namespace Resto.Framework.Common
{
    public static class ListHelper
    {
        public static T GetOrDefault<T>(this List<T> list, int index, T defaultValue)
        {
            return 0 <= index && index < list.Count ? list[index] : defaultValue;
        }

        public static T GetOrDefault<T>(this List<T> list, int index)
        {
            return list.GetOrDefault(index, default(T));
        }

        /// <summary>
        /// Обрабатывает каждый элемент списка
        /// </summary>
        /// <typeparam name="T">Тип элемента списка</typeparam>
        /// <param name="list">Список, который необходимо обработать</param>
        /// <param name="processFunc">Делегат для обработки элемента списка</param>
        /// <returns>Обработанный список</returns>
        public static List<T> ProcessEach<T>(this List<T> list, Func<T, T> processFunc)
        {
            for (var i = 0; i < list.Count; i++)
                list[i] = processFunc(list[i]);
            return list;
        }
    }
}
