using System.Diagnostics.Contracts;

using JetBrains.Annotations;

namespace Resto.Framework.Localization
{
    /// <summary>
    /// Класс, представляющий собой настройки локализации для класса <see cref="Resto.Framework.Localization.Localizer"/>.
    /// </summary>
    public class LocalizerSettings
    {
        /// <summary>
        /// Значение пустого варианта локали, применяется когда не нужны отраслевые уточнения.
        /// </summary>
        public const string LocaleVariantEmpty = "";

        private readonly string twoLetterLanguage;
        private readonly string localeVariant;
        private readonly string cultureName;

        /// <summary>
        /// Создает и инициализирует экземпляр класса.
        /// </summary>
        /// <param name="twoLetterLanguage">Название языка в каноническом виде, например "ru".</param>
        /// <param name="localeVariant">Строка, идентифицирующая отраслевую локаль, например "iikoptrl", или <see cref="LocaleVariantEmpty"/> в случае, когда отраслевое уточнение не требуется.</param>
        /// <param name="cultureName">Строка с именем культуры. В отличае от языка может содержать регион, например "ru-RU".</param>
        public LocalizerSettings(string twoLetterLanguage, string localeVariant, string cultureName)
        {
            Contract.Requires(twoLetterLanguage != null);
            Contract.Requires(twoLetterLanguage.Length == 2);
            Contract.Requires(localeVariant != null);
            Contract.Requires(cultureName != null);

            this.twoLetterLanguage = twoLetterLanguage;
            this.localeVariant = localeVariant;
            this.cultureName = cultureName;
        }

        /// <summary>
        /// Строка из двух символов, идентифицирующая текущую языковую локализацию.
        /// </summary>
        [NotNull]
        public string TwoLetterLanguage
        {
            get
            {
                Contract.Ensures(Contract.Result<string>() != null);
                Contract.Ensures(Contract.Result<string>().Length == 2);

                return twoLetterLanguage;
            }
        }

        /// <summary>
        /// Имя культуры.
        /// </summary>
        [NotNull]
        public string CultureName
        {
            get
            {
                Contract.Ensures(Contract.Result<string>() != null);

                return cultureName;
            }
        }

        /// <summary>
        /// Строка, идентифицирующая текущую отраслевую локализацию, или <see cref="LocaleVariantEmpty"/> в случае, когда отраслевое уточнение не требуется..
        /// </summary>
        [NotNull]
        public string LocaleVariant
        {
            get
            {
                Contract.Ensures(Contract.Result<string>() != null);

                return localeVariant;
            }
        }

        public override bool Equals(object obj)
        {
            LocalizerSettings other = obj as LocalizerSettings;
            return (other != null) ? Equals(other) : false;
        }

        public bool Equals(LocalizerSettings other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return Equals(other.twoLetterLanguage, twoLetterLanguage) && Equals(other.localeVariant, localeVariant) && Equals(other.cultureName, cultureName);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int result = (twoLetterLanguage != null ? twoLetterLanguage.GetHashCode() : 0);
                result = (result*397) ^ (localeVariant != null ? localeVariant.GetHashCode() : 0);
                result = (result*397) ^ (cultureName != null ? cultureName.GetHashCode() : 0);
                return result;
            }
        }
    }
}
