using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Reflection;
using System.Resources;

using JetBrains.Annotations;
using Resto.Framework.Common;

namespace Resto.Framework.Localization
{
    /// <summary>
    /// Класс, предоставляющий доступ к ресурсам модуля.
    /// Данные получаются из встроенных ресурсов и уточняются с помощью файлов
    /// языковой и отраслевой локализаций.
    /// </summary>
    public class Localizer
    {
        public const string LocaleVariantEmpty = "";

        #region Static Members

        #region Static Fields

        private static string twoLetterLanguage = "";
        private static string localeVariant = LocaleVariantEmpty;
        private static readonly List<Localizer> loadedLocalizers = new List<Localizer>();

        #endregion Static Fields

        #region Static Properties

        /// <summary>
        /// Строка, идентифицирующая текущую языковую локализацию.
        /// </summary>
        [NotNull]
        public static string TwoLetterLanguage
        {
            get
            {
                Contract.Ensures(Contract.Result<string>() != null);

                return twoLetterLanguage;
            }
        }

        /// <summary>
        /// Строка, идентифицирующая текущую отраслевую локализацию.
        /// </summary>
        [NotNull]
        public static string LocaleVariant
        {
            get
            {
                Contract.Ensures(Contract.Result<string>() != null);

                return localeVariant;
            }
        }

        #endregion Static Properties

        #region Static Methods

        /// <summary>
        /// Устанавливает текущую локаль.
        /// </summary>
        /// <param name="twoLetterLanguage">Название языка в каноническом виде, например "ru".</param>
        /// <param name="localeVariant">Строка, идентифицирующая отраслевую локаль, например "iikoptrl", или пустая строка.</param>
        /// <remarks>
        /// После установки локали для всех зарегистрированных локализаторов производится перегрузка ресурсов.
        /// </remarks>
        public static void SetLocale([NotNull] string twoLetterLanguage, [NotNull] string localeVariant)
        {
            Contract.Requires(twoLetterLanguage != null);
            Contract.Requires(localeVariant != null);
            // логическая импликация: (localeVariant.Length != 0) -> (twoLetterLanguage.Length > 0)
            Contract.Requires(localeVariant.Length == 0 || twoLetterLanguage.Length > 0);

            if (Localizer.twoLetterLanguage == twoLetterLanguage
                && Localizer.localeVariant == localeVariant)
            {
                return;
            }

            Localizer.twoLetterLanguage = twoLetterLanguage;
            Localizer.localeVariant = localeVariant;

            ReloadAll();
        }

        /// <summary>
        /// Создает локализатор для указанного ресурсного файла.
        /// </summary>
        /// <param name="fileName">Имя ресурсного файла, для которого создается локализатор.</param>
        /// <param name="rmNamespace">Полный "ресурсный путь" к файлу (без расширения) для доступа к нему через менеджер ресурсов.</param>
        /// <param name="assembly">Сборка, содержащая файл в качестве встроенных ресурсов.</param>
        /// <returns>Локализатор, позволяющий получать по строковому ключу локализованные данные.</returns>
        public static Localizer Create(string fileName, string rmNamespace, Assembly assembly)
        {
            Localizer localizer = new Localizer(fileName, rmNamespace, assembly);
            RegisterLocalizer(localizer);
            localizer.Load();
            return localizer;
        }

        private static void RegisterLocalizer(Localizer localizer)
        {
            loadedLocalizers.Add(localizer);
        }

        private static void UnregisterLocalizer(Localizer localizer)
        {
            loadedLocalizers.Remove(localizer);
        }

        public static void LoadAll()
        {
            loadedLocalizers.ForEach(localizer => localizer.Load());
        }

        public static void ReloadAll()
        {
            loadedLocalizers.ForEach(localizer => localizer.Clear());
            LoadAll();
        }

        #endregion Static Methods

        #endregion Static Members

        #region Fields

        private readonly string rsxFileName;
        private readonly Dictionary<string, Image> dataImageCache = new Dictionary<string, Image>();
        private readonly Dictionary<string, string> dataStringCache = new Dictionary<string, string>();
        private readonly Dictionary<string, object> dataCache = new Dictionary<string, object>();
        private readonly object syncObj = new object();
        private readonly ResourceManager resourceManager;

        #endregion Fields

        #region Constructors

        private Localizer(string fileName, string rmNamespace, Assembly assembly)
        {
            rsxFileName = fileName;
            resourceManager = new ResourceManager(rmNamespace, assembly);
        }

        #endregion Constructors

        #region Methods

        private void Load()
        {
            lock (syncObj)
            {
                ResourceLoader.LoadResources(rsxFileName, resourceManager, dataImageCache, dataStringCache, dataCache);
            }
        }

        private void Clear()
        {
            lock (syncObj)
            {
                dataImageCache.Clear();
                dataStringCache.Clear();
                dataCache.Clear();
            }
        }

        public T GetFromResources<T>(string code)
        {
            lock (syncObj)
            {
                return dataCache.ContainsKey(code) ? (T) dataCache[code] : (T) resourceManager.GetObject(code);
            }
        }

        public string GetStringFromResources(string code)
        {
            lock (syncObj)
            {
                var str = dataStringCache.ContainsKey(code) ? dataStringCache[code] : resourceManager.GetString(code);
                if (str == null)
                    throw new RestoException("Localized string is not registered");
                return str.Replace("\\n", "\n").Replace("\\t", "\t");
            }
        }

        #endregion Methods
    }
}