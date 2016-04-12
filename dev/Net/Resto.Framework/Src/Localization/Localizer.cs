using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Threading;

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
        #region Static Members

        #region Static Fields

        // Нужно будет за-null-ить после фикса фронтовых тестов.
        private static volatile LocalizerSettings settings = new LocalizerSettings("ru", LocalizerSettings.LocaleVariantEmpty, "ru-RU");
        private static volatile CultureInfo culture = CultureInfo.GetCultureInfo(settings.CultureName);
        private static readonly HashSet<Localizer> loadedLocalizers = new HashSet<Localizer>();
        /// <summary>
        /// Объект для синхронизации при работе со списком загруженных локализаторов.
        /// </summary>
        private static readonly object localizerListSync = new object();

        #endregion Static Fields

        #region Static Properties

        /// <summary>
        /// Возвращает или устанавливает настройки локализации.
        /// </summary>
        /// <remarks>
        /// После установки настроек локализации для всех зарегистрированных локализаторов производится перегрузка ресурсов.
        /// Для проверки, установлены ли настройки локализации, используйте свойство <see cref="IsConfigured" />.
        /// </remarks>
        /// <exception cref="Resto.Framework.Common.RestoException">
        /// В случае попытки получения значения свойства до его первой установки, выбрасывается исключение.
        /// </exception>
        /// <seealso cref="IsConfigured" />
        [NotNull]
        public static LocalizerSettings Settings
        {
            get
            {
                Contract.Ensures(Contract.Result<LocalizerSettings>() != null);

                if (settings == null)
                    throw new RestoException("Localizer's settings aren't set. Use \"Localizer.Settings\" property to set localization settings before using it.");

                return settings;
            }
            set
            {
                Contract.Requires(value != null);

                var oldSettings = settings;
                if (value.Equals(oldSettings))
                    return;

                // Используем оптимистическую блокировку.
#pragma warning disable 420
                // http://msdn.microsoft.com/en-us/library/4bw5ewxy(VS.80).aspx
                Interlocked.CompareExchange<LocalizerSettings>(ref settings, value, oldSettings);
#pragma warning restore 420

                ReloadAll();
            }
        }

        /// <summary>
        /// Возвращает <c>true</c> если настройки локализации <see cref="Settings"/> были установлены, иначе - <c>false</c>.
        /// </summary>
        /// <seealso cref="Settings" />
        public static bool IsConfigured
        {
            get { return settings != null; }
        }

        #endregion Static Properties

        #region Static Methods

        /// <summary>
        /// Создает локализатор для указанного ресурсного файла.
        /// </summary>
        /// <param name="fileName">Имя ресурсного файла, для которого создается локализатор.</param>
        /// <param name="rmNamespace">Полный "ресурсный путь" к файлу (без расширения) для доступа к нему через менеджер ресурсов.</param>
        /// <param name="assembly">Сборка, содержащая файл в качестве встроенных ресурсов.</param>
        /// <returns>Локализатор, позволяющий получать по строковому ключу локализованные данные.</returns>
        public static Localizer Create([NotNull] string fileName, [NotNull] string rmNamespace, [NotNull] Assembly assembly)
        {
            Contract.Requires(String.IsNullOrEmpty(fileName));
            Contract.Requires(String.IsNullOrEmpty(rmNamespace));
            Contract.Requires(assembly != null);

            var localizer = new Localizer(fileName, rmNamespace, assembly);
            lock (localizerListSync)
            {
                if (!loadedLocalizers.Contains(localizer))
                {
                    localizer.Load();
                    RegisterLocalizer(localizer);
                }
            }
            return localizer;
        }

        private static void RegisterLocalizer(Localizer localizer)
        {
            lock (localizerListSync)
            {
                loadedLocalizers.Add(localizer);
            }
        }

        public static void ReloadAll()
        {
            lock (localizerListSync)
            {
                culture = CultureInfo.GetCultureInfo(settings.CultureName);
                foreach (var localizer in loadedLocalizers)
                {
                    lock (localizer.dataSync)
                    {
                        localizer.Clear();
                        localizer.Load();
                    }
                }
            }
        }

        #endregion Static Methods

        #endregion Static Members

        #region Fields

        private readonly string rsxFileName;
        private readonly Dictionary<string, string> dataStringCache = new Dictionary<string, string>();
        /// <summary>
        /// Объект для синхронизации при работе с данными локализатора.
        /// </summary>
        private readonly object dataSync = new object();
        private readonly ResourceManager resourceManager;
        /// <summary>
        /// Хэш-код сборки, которая используется при создании объекта. Используется для подстраховки от коллизий.
        /// </summary>
        private readonly int assemblyHashCode;
        /// <summary>
        /// Хэш-код объекта, рассчитываемый при создании и не меняющийся в дальнейшем, так как рассчитывается по readonly-полям.
        /// </summary>
        private readonly int calculatedHashCode;

        #endregion Fields

        #region Constructors

        private Localizer(string fileName, string rmNamespace, Assembly assembly)
        {
            rsxFileName = fileName;
            resourceManager = new ResourceManager(rmNamespace, assembly);
            assemblyHashCode = assembly.GetHashCode();
            calculatedHashCode = fileName.GetHashCode() ^ rmNamespace.GetHashCode() ^ assemblyHashCode;
        }

        #endregion Constructors

        #region Methods

        private void Load()
        {
            lock (dataSync)
            {
                ResourceLoader.LoadResources(rsxFileName, resourceManager, dataStringCache);
            }
        }

        private void Clear()
        {
            lock (dataSync)
            {
                dataStringCache.Clear();
            }
        }

        /// <summary>
        /// Возвращает локализованное значение строкового ресурса по указанному ключу.
        /// </summary>
        /// <param name="code">Ключ строкового ресурса.</param>
        /// <returns>Локализованное значение строкового ресурса.</returns>
        [NotNull]
        public string GetStringFromResources([NotNull] string code)
        {
            lock (dataSync)
            {
                string str;
                if (!dataStringCache.TryGetValue(code, out str))
                    str = resourceManager.GetString(code, culture);

                if (str == null)
                    throw new RestoException(String.Format("String resource with key \"{0}\" is not registered", code));

                return StrReplace(str);
            }
        }

        [CanBeNull]
        public string TryGetStringFromResources([NotNull] string code)
        {
            lock (dataSync)
            {
                string str;
                if (!dataStringCache.TryGetValue(code, out str))
                    str = resourceManager.GetString(code);

                if (str == null)
                    return null;

                return StrReplace(str);
            }
        }

        private static string StrReplace([NotNull] string str)
        {
            return str.Replace("\\n", "\n").Replace("\\t", "\t");
        }

        #endregion Methods

        #region Overridden Methods

        public override bool Equals(object obj)
        {
            var other = obj as Localizer;
            if (other == null)
            {
                return false;
            }
            return GetHashCode() == other.GetHashCode()
                && assemblyHashCode == other.assemblyHashCode
                && String.Equals(rsxFileName, other.rsxFileName, StringComparison.InvariantCultureIgnoreCase)
                && String.Equals(resourceManager.BaseName, other.resourceManager.BaseName, StringComparison.InvariantCulture);
        }

        public override int GetHashCode()
        {
            return calculatedHashCode;
        }

        #endregion Overridden Methods
    }
}