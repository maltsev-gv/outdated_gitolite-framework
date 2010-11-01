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

        /// <summary>
        /// Создает и инициализирует экземпляр класса.
        /// </summary>
        /// <param name="twoLetterLanguage">Название языка в каноническом виде, например "ru".</param>
        /// <param name="localeVariant">Строка, идентифицирующая отраслевую локаль, например "iikoptrl", или <see cref="LocaleVariantEmpty"/> в случае, когда отраслевое уточнение не требуется.</param>
        public LocalizerSettings(string twoLetterLanguage, string localeVariant)
        {
            Contract.Requires(twoLetterLanguage != null);
            Contract.Requires(twoLetterLanguage.Length == 2);
            Contract.Requires(localeVariant != null);

            this.twoLetterLanguage = twoLetterLanguage;
            this.localeVariant = localeVariant;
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
            if (other == null)
                return false;

            return this.TwoLetterLanguage == other.TwoLetterLanguage
                && this.LocaleVariant == other.LocaleVariant;
        }
    }
}
