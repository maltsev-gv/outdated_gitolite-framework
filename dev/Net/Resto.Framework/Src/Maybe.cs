using System;
using System.Collections.Generic;

namespace Resto.Framework.Src
{
    /// <summary>
    /// Тип-обёртка для значений. Допускает отсутствие значения (<see cref="Empty"/>).
    /// В отличие от <see cref="Nullable{T}"/> можно обернуть значение reference-типа.
    /// </summary>
    /// <typeparam name="T">Тип обёрнутого значения</typeparam>
    public struct Maybe<T> : IEquatable<Maybe<T>>
    {
        #region Fields
        private readonly bool hasValue;
        private readonly T value;
        #endregion

        #region Ctor
        public Maybe(T value)
        {
            hasValue = true;
            this.value = value;
        }
        #endregion

        #region Props
        /// <summary>
        /// Отсутствующее значение для типа <typeparamref name="T" />.
        /// </summary>
        public static Maybe<T> Empty
        {
            get { return new Maybe<T>(); }
        }

        /// <summary>
        /// Возвращает флаг, определяющий наличие/отсутствие значения.
        /// </summary>
        public bool HasValue
        {
            get { return hasValue; }
        }

        /// <summary>
        /// Обёрнутое значение.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Значение отсутствует.
        /// </exception>
        public T Value
        {
            get
            {
                if (!hasValue)
                    throw new InvalidOperationException();

                return value;
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Возвращает this, если есть значение или <paramref name="other"/>, если значение отсутствует.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public Maybe<T> Or(Maybe<T> other)
        {
            return hasValue ? this : other;
        }

        public bool Equals(Maybe<T> other)
        {
            return hasValue ? other.hasValue && EqualityComparer<T>.Default.Equals(value, other.value) : !other.hasValue;
        }

        public override bool Equals(object obj)
        {
            return obj is Maybe<T> && Equals((Maybe<T>)obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (hasValue.GetHashCode() * 397) ^ EqualityComparer<T>.Default.GetHashCode(value);
            }
        }

        public static bool operator ==(Maybe<T> left, Maybe<T> right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Maybe<T> left, Maybe<T> right)
        {
            return !left.Equals(right);
        }

        public static implicit operator Maybe<T>(T value)
        {
            return new Maybe<T>(value);
        }

        public override string ToString()
        {
            if (!hasValue)
                return "Maybe.Empty";

            if (value == null)
                return "Maybe(null)";

            return string.Format("Maybe({0})", value);
        }
        #endregion
    }
}