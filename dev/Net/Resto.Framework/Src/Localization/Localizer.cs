using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Resources;

namespace Resto.Framework.Localization
{
    /// <summary>
    /// Класс, предоставляющий доступ к ресурсам модуля. Ресурсы берутся из resx-файла, либо из встроенных ресурсов, если файл не задан
    /// </summary>
    public class Localizer
    {
        private readonly string rsxFileName;
        private readonly Dictionary<string, Image> dataImageCache = new Dictionary<string, Image>();
        private readonly Dictionary<string, string> dataStringCache = new Dictionary<string, string>();
        private readonly Dictionary<string, object> dataCache = new Dictionary<string, object>();
        private readonly object syncObj = new object();

        private readonly ResourceManager resourceManager;

        public Localizer(string fileName, string rmNamespace, Assembly assembly)
        {
            LocalizersManager.RegisterLocalizer(this);
            rsxFileName = fileName;
            resourceManager = new ResourceManager(rmNamespace, assembly);
            Load(LocalizersManager.CurrentLoader);
        }

        internal void Load(ResourceLoader loader)
        {
            lock (syncObj)
            {
                loader.LoadResources(rsxFileName, resourceManager, dataImageCache, dataStringCache, dataCache);
            }
        }

        internal void Clear()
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
                return str == null ? string.Empty : str.Replace("\\n", "\n").Replace("\\t", "\t");
            }
        }
    }
}