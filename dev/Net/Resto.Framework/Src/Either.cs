using System;
using System.Collections.Generic;

using JetBrains.Annotations;

namespace Resto.Framework.Src
{
    /// <summary>
    /// Тип-обёртка для одного из двух значений, левого или правого.
    /// </summary>
    /// <typeparam name="TLeft">Тип левого значения.</typeparam>
    /// <typeparam name="TRight">Тип правого значения.</typeparam>
    public struct Either<TLeft, TRight> : IEquatable<Either<TLeft, TRight>>
    {
        #region Fields
        private readonly bool isRight;
        private readonly TLeft left;
        private readonly TRight right;
        #endregion

        #region Ctor & Factory Methods
        private Either(bool isRight, TLeft left = default(TLeft), TRight right = default(TRight))
        {
            this.isRight = isRight;
            this.left = left;
            this.right = right;
        }

        public static Either<TLeft, TRight> CreateLeft(TLeft value)
        {
            return new Either<TLeft, TRight>(false, value);
        }

        public static Either<TLeft, TRight> CreateRight(TRight value)
        {
            return new Either<TLeft, TRight>(true, right: value);
        }
        #endregion

        #region Props
        /// <summary>
        /// Возвращает флаг наличия левого значения.
        /// </summary>
        public bool IsLeft
        {
            get { return !isRight; }
        }

        /// <summary>
        /// Возвращает флаг наличия правого значения.
        /// </summary>
        public bool IsRight
        {
            get { return isRight; }
        }

        /// <summary>
        /// Левое значение.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Левого значения нет, а есть правое.
        /// </exception>
        public TLeft Left
        {
            get
            {
                if (isRight)
                    throw new InvalidOperationException();

                return left;
            }
        }

        /// <summary>
        /// Правое значение.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Правого значения нет, а есть левое.
        /// </exception>
        public TRight Right
        {
            get
            {
                if (!isRight)
                    throw new InvalidOperationException();

                return right;
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// В зависимости от того, какое значение хранится, вызывает соответствующую функцию и возвращает результат.
        /// </summary>
        /// <typeparam name="TResult">Тип возвращаемого значения.</typeparam>
        /// <param name="ofLeft">Функция для левого значения.</param>
        /// <param name="ofRight">Функция для правого значения.</param>
        /// <returns>Результат, который вернула вызванная функция.</returns>
        public TResult Case<TResult>([NotNull] Func<TLeft, TResult> ofLeft, [NotNull] Func<TRight, TResult> ofRight)
        {
            if (ofLeft == null)
                throw new ArgumentNullException("ofLeft");
            if (ofRight == null)
                throw new ArgumentNullException("ofRight");

            return isRight ? ofRight(right) : ofLeft(left);
        }

        /// <summary>
        /// В зависимости от того, какое значение хранится, вызывает соответствующее действие.
        /// </summary>
        /// <param name="ofLeft">Действие для левого значения.</param>
        /// <param name="ofRight">Действие для правого значения.</param>
        public void Case([NotNull] Action<TLeft> ofLeft, [NotNull] Action<TRight> ofRight)
        {
            if (ofLeft == null)
                throw new ArgumentNullException("ofLeft");
            if (ofRight == null)
                throw new ArgumentNullException("ofRight");

            if (isRight)
                ofRight(right);
            else
                ofLeft(left);
        }

        public override string ToString()
        {
            return isRight
                ? (right == null ? "Right(null)" : string.Format("Right({0})", right))
                : (left == null ? "Left(null)" : string.Format("Left({0})", left));
        }

        #region Equality
        public bool Equals(Either<TLeft, TRight> other)
        {
            return isRight
                ? other.isRight && EqualityComparer<TRight>.Default.Equals(right, other.right)
                : !other.isRight && EqualityComparer<TLeft>.Default.Equals(left, other.left);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj))
                return false;

            return obj is Either<TLeft, TRight> && Equals((Either<TLeft, TRight>)obj);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = isRight.GetHashCode();
                hashCode = (hashCode * 397) ^ EqualityComparer<TLeft>.Default.GetHashCode(left);
                hashCode = (hashCode * 397) ^ EqualityComparer<TRight>.Default.GetHashCode(right);
                return hashCode;
            }
        }

        public static bool operator ==(Either<TLeft, TRight> left, Either<TLeft, TRight> right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(Either<TLeft, TRight> left, Either<TLeft, TRight> right)
        {
            return !left.Equals(right);
        }
        #endregion

        #endregion
    }
}