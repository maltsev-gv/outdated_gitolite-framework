using System;

using JetBrains.Annotations;

namespace Resto.Framework.Src.Common
{
    public sealed class NameValuePair
    {
        #region Fields
        [NotNull]
        private readonly string name;

        [NotNull]
        private readonly object value;
        #endregion

        #region Ctors
        /// <summary>
        /// Конструктор для сериализатора
        /// </summary>
        [UsedImplicitly]
        private NameValuePair()
        {}

        public NameValuePair([NotNull] string name, [NotNull] object value)
        {
            if (name == null)
                throw new ArgumentNullException("name");
            if (value == null)
                throw new ArgumentNullException("value");

            this.name = name;
            this.value = value;
        }
        #endregion

        #region Props
        [NotNull]
        public string Name
        {
            get { return name; }
        }

        [NotNull]
        public object Value
        {
            get { return value; }
        }
        #endregion
    }
}