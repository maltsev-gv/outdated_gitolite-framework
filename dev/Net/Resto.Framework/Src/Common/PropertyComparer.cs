using System;
using System.Collections.Generic;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Компарер для сравнения объектов по некоторому свойству/выражению.
    /// </summary>
    /// <typeparam name="T">Тип сравниваемых объектов.</typeparam>
    /// <typeparam name="U">Тип свойства (или выражения), по которому сравниваются объекты.</typeparam>
    /// <remarks>
    /// Реализует стандартную логику сравнения объектов (null меньше любого экземпляра объекта).
    /// Для сравнения значений свойства используется <see cref="Comparer{U}.Default.Compare"/>.
    /// Для сравнения объектов по строковым свойствам/выражениям предпочтительнее использовать <see cref="StringPropertyComparer{T}"/>,
    /// так как он производит сравнение строк с учетом регистра и текущей культуры.
    /// </remarks>
    /// <seealso cref="StringPropertyComparer{T}"/>
    public class PropertyComparer<T, U> : IComparer<T>
        where T : class
        where U : IComparable<U>
    {
        private readonly Func<T, U> propertySelector;

        /// <summary>
        /// Создает и инциализирует экземпляр класса.
        /// </summary>
        /// <param name="propertySelector">Делегат для получения значения свойства (или выражения) объекта, по которому производится сравнение.</param>
        public PropertyComparer([NotNull]Func<T, U> propertySelector)
        {
            this.propertySelector = propertySelector;
        }

        #region IComparer<T> Members

        public int Compare(T x, T y)
        {
            if (x == y)
                return 0;
            else if (x == null)
                return -1;
            else if (y == null)
                return 1;
            else
                return Comparer<U>.Default.Compare(propertySelector(x), propertySelector(y));
        }

        #endregion IComparer<T> Members
    }

    /// <summary>
    /// Компарер для сравнения объектов по строковому свойству/выражению.
    /// </summary>
    /// <typeparam name="T">Тип сравниваемых объектов.</typeparam>
    /// <remarks>
    /// Сравнивает объекты по значению строкового свойства (выражения) с учетом регистра и текущей культуры.
    /// Реализует стандартную логику сравнения объектов (null меньше любого экземпляра объекта).
    /// </remarks>
    /// <seealso cref="PropertyComparer{T, U}"/>
    public class StringPropertyComparer<T> : IComparer<T>
        where T : class
    {
        private readonly Func<T, string> propertySelector;

        /// <summary>
        /// Создает и инциализирует экземпляр класса.
        /// </summary>
        /// <param name="propertySelector">Делегат для получения значения свойства объекта (или строкового выражения), по которому производится сравнение.</param>
        public StringPropertyComparer([NotNull]Func<T, string> propertySelector)
        {
            this.propertySelector = propertySelector;
        }

        #region IComparer<T> Members

        public int Compare(T x, T y)
        {
            if (x == y)
                return 0;
            else if (x == null)
                return -1;
            else if (y == null)
                return 1;
            else
                return String.Compare(propertySelector(x), propertySelector(y));
        }

        #endregion IComparer<T> Members
    }
}
