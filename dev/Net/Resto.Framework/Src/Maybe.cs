using System;
using System.Collections.Generic;

namespace Resto.Framework.Src
{
    public struct Maybe<T> : IEquatable<Maybe<T>>
    {
        #region Fields
        private readonly bool hasValue;
        private readonly T value;
        #endregion

        #region Ctor
        public Maybe(T value)
            : this()
        {
            hasValue = true;
            this.value = value;
        }
        #endregion

        #region Props
        public static Maybe<T> Empty
        {
            get { return new Maybe<T>(); }
        }

        public bool IsEmpty
        {
            get { return !hasValue; }
        }

        public bool HasValue
        {
            get { return hasValue; }
        }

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
        public T GetValueOrDefault()
        {
            return value;
        }

        public T GetValueOrDefault(T defaultValue)
        {
            return hasValue ? value : defaultValue;
        }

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
            if (ReferenceEquals(null, obj))
                return false;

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
        #endregion
    }
}