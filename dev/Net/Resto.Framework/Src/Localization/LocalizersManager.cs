using System.Collections.Generic;

namespace Resto.Framework.Localization
{
    public static class LocalizersManager
    {
        public const string DefaultResourceFolder = "Resources";
        public const string PetroleumResourceFolder = "Resources.Petroleum";

        private static readonly ResourceLoader defaultLoader = new ResourceLoader(DefaultResourceFolder);
        private static ResourceLoader overridenResourceLoader;

        private static readonly List<Localizer> loadedLocalizers = new List<Localizer>();

        public static void RegisterLocalizer(Localizer localizer)
        {
            loadedLocalizers.Add(localizer);
        }

        public static void UnregisterLocalizer(Localizer localizer)
        {
            loadedLocalizers.Remove(localizer);
        }

        public static ResourceLoader CurrentLoader
        {
            get { return overridenResourceLoader ?? defaultLoader;}            
        }

        public static void Load()
        {
            loadedLocalizers.ForEach(localizer => localizer.Load(CurrentLoader));
        }

        public static void Reload()
        {
            loadedLocalizers.ForEach(localizer => localizer.Clear());
            Load();
        }

        public static void SetResourceFolder(string folder)
        {
            bool isDefaultResourceFolder = string.Compare(folder, DefaultResourceFolder, true) == 0;
            // если устанавливается дефолтный каталог и ранее был определен перекрытый каталог - перезагружаем все ресурсы в дефолтное значение
            if ((isDefaultResourceFolder) && (overridenResourceLoader != null))
            {
                overridenResourceLoader = null;
                Reload();
                return;
            }
            // если устанавлается другой перекрытый каталог - перезагружаем все ресурсы из нового перекрытого каталога
            if (!isDefaultResourceFolder && (overridenResourceLoader != null) 
                && (string.Compare(folder, overridenResourceLoader.ResourceFolder, true) != 0))
            {
                overridenResourceLoader = new ResourceLoader(folder);
                Reload();
                return;
            }
            // если устанавливается перекрытый каталог взамен дефолтного - дозагружаем ресурсы (полная очистка не делается)
            if (!isDefaultResourceFolder && (overridenResourceLoader == null))
            {
                overridenResourceLoader = new ResourceLoader(folder);
                Load();
            }
            // устанавливается тот же каталог (дефолтный или перекрытый) - ничего не делаем
        }
    }
}