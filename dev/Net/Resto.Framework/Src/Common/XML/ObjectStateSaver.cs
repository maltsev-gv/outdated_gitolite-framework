using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Resto.Framework.Common;

namespace Resto.Framework.Xml
{
    /// <summary>
    /// Состояние загрузки объекта
    /// </summary>
    public enum LoadState
    {
        /// <summary>
        /// Объект восстановлен без ошибок из предыдущего состояния
        /// </summary>
        Normal,

        /// <summary>
        /// Предыдущее состояние отсутствует
        /// </summary>
        IsNew,

        /// <summary>
        /// Предыдущее состояние повреждено
        /// </summary>
        Corrupt
    }

    /// <summary>
    /// Класс для сохранения / восстановления объектов с помощью 
    /// стандартных механизмов сериализации
    /// </summary>
    public static class ObjectStateSaver
    {

        // логгер
        private static readonly LogWrapper logWrapper = new LogWrapper(typeof(ObjectStateSaver));

        // кэшированные сериализаторы для классов
        private static readonly Dictionary<Type, XmlSerializer> serializers =
            new Dictionary<Type, XmlSerializer>();

        /// <summary>
        /// Возвратить сериалиализатор для класса
        /// </summary>
        /// <param name="serializedType">Тип для сериализации</param>
        /// <returns></returns>
        private static XmlSerializer CheckType(Type serializedType)
        {
            XmlSerializer result;
            if (!serializers.TryGetValue(serializedType, out result))
            {
                result = new XmlSerializer(serializedType);
                serializers[serializedType] = result;
            }
            return result;
        }

        #region Сохранение
        
        /// <summary>
        /// Сохранить состояние объекта в файл
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="fileName">Название файла</param>
        /// <param name="savedObject">Объект для сохранения</param>
        /// <returns>true - объект сохранен / false - объект не сохранен</returns>
        public static bool SaveObjectState<T>(string fileName, T savedObject)
        {
            try
            {
                var serializer = CheckType(savedObject.GetType());
                using (var fs = new FileStream(fileName, FileMode.Create))
                {
                    serializer.Serialize(fs, savedObject);
                }
                return true;
            }
            catch (Exception e)
            {
                logWrapper.Log.Error("Error on save object state: " + e);
                return false;
            }
        }

        /// <summary>
        /// Сохранить состояние объекта в XmlWriter
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="writer">экземпляр XmlWriter</param>
        /// <param name="savedObject">Объект для сохранения</param>
        /// <returns>true - объект сохранен / false - объект не сохранен</returns>
        public static bool SaveObjectState<T>(XmlWriter writer, T savedObject)
        {
            try
            {
                XmlSerializer serializer = CheckType(savedObject.GetType());
                serializer.Serialize(writer, savedObject);
                return true;
            }
            catch (Exception e)
            {
                logWrapper.Log.Error("Error on save object state: " + e);
                return false;
            }
        }

        /// <summary>
        /// Сохранить состояние объекта в TextWriter
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="writer">экземпляр TextWriter</param>
        /// <param name="savedObject">Объект для сохранения</param>
        /// <returns>true - объект сохранен / false - объект не сохранен</returns>
        public static bool SaveObjectState<T>(TextWriter writer, T savedObject)
        {
            try
            {
                XmlSerializer serializer = CheckType(savedObject.GetType());
                serializer.Serialize(writer, savedObject);
                return true;
            }
            catch (Exception e)
            {
                logWrapper.Log.Error("Error on save object state: " + e);
                return false;
            }
        }



        /// <summary>
        /// Сохранить состояние объекта в StringBuilder (для отладки)
        /// </summary>
        /// <param name="sb">StringBuilder</param>
        /// <param name="savedObject">Объект для сохранения</param>
        public static void SaveObjectState(StringBuilder sb, object savedObject)
        {
            Type type = savedObject.GetType();
            PropertyInfo[] propInfos = type.GetProperties(
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
            foreach (PropertyInfo pi in propInfos)
            {
                sb.AppendFormat(
                    "{0,-30}: {1,-30}{2}", 
                    pi.Name, pi.GetValue(savedObject, null), Environment.NewLine);
            }
        }

        #endregion

        #region Загрузка

        #region Obsolete

        public static bool LoadObjectState<T>(string fileName, out T restoredObject)
        {
            return LoadObject(fileName, typeof(T), out restoredObject) == LoadState.Normal;
        }

        public static bool LoadObjectState<T>(string fileName, Type restoredObjectType,
            out T restoredObject) 
        {
            return LoadObject(fileName, restoredObjectType, out restoredObject) == LoadState.Normal;
        }

        public static bool LoadObjectState<T>(XmlReader reader, Type restoredObjectType,
            out T restoredObject) where T: class
        {
            return LoadObject(reader, restoredObjectType, out restoredObject) == LoadState.Normal;
        }

        #endregion


        /// <summary>
        /// Загрузить объект из файла
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="fileName">Название файла</param>
        /// <param name="restoredObject">Загруженный объект</param>
        /// <returns>true - объект загружен успешно / false - при загрузке объекта произошла ошибка</returns>         
        public static LoadState LoadObject<T>(string fileName, out T restoredObject)
        {
            return LoadObject(fileName, typeof (T), out restoredObject);
        }
        
        /// <summary>
        /// Загрузить объект из файла
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="fileName">Название файла</param>
        /// <param name="restoredObjectType">Тип объекта (для загрузки классов-наследников)</param>
        /// <param name="restoredObject">Загруженный объект</param>
        /// <returns>состояние загрузки объекта</returns>
        public static LoadState LoadObject<T>(string fileName, Type restoredObjectType,
            out T restoredObject)
        {
            restoredObject = default(T);
            if (!File.Exists(fileName))
                return LoadState.IsNew;

            FileStream fs = null;
            try
            {
                XmlSerializer serializer = CheckType(restoredObjectType);
                fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                restoredObject = (T)serializer.Deserialize(fs);
                return LoadState.Normal;
            }
            catch (Exception e)
            {
                logWrapper.Log.ErrorFormat("Error on load object state ['{0}']: {1}", fileName, e);
                return LoadState.Corrupt;
            }
            finally
            {
                if (fs != null)
                    fs.Close();
            }                                    
        }
        
        /// <summary>
        /// Загрузить объект из XmlReader
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="reader">Экземпляр XmlReader</param>
        /// <param name="restoredObjectType">Тип объекта (для загрузки классов-наследников)</param>
        /// <param name="restoredObject">Загруженный объект</param>
        /// <returns>состояние загрузки объекта</returns>
        public static LoadState LoadObject<T>(XmlReader reader, Type restoredObjectType,
            out T restoredObject) where T : class
        {
            restoredObject = default(T);
            try
            {
                XmlSerializer serializer = CheckType(restoredObjectType);
                restoredObject = (T)serializer.Deserialize(reader);
            }
            catch (InvalidOperationException e)
            {
                logWrapper.Log.Error("Error on load object state: " + e);
            }
            return restoredObject == null ? LoadState.Corrupt : LoadState.Normal;
        }

        /// <summary>
        /// Загрузить объект из XmlReader
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="reader">Экземпляр XmlReader</param>
        /// <param name="restoredObjectType">Тип объекта (для загрузки классов-наследников)</param>
        /// <param name="restoredObject">Загруженный объект</param>
        /// <returns>состояние загрузки объекта</returns>
        public static LoadState LoadObject<T>(TextReader reader, Type restoredObjectType,
            out T restoredObject) where T : class
        {
            restoredObject = default(T);
            try
            {
                XmlSerializer serializer = CheckType(restoredObjectType);
                restoredObject = (T)serializer.Deserialize(reader);
            }
            catch (InvalidOperationException e)
            {
                logWrapper.Log.Error("Error on load object state: " + e);
            }
            return restoredObject == null ? LoadState.Corrupt : LoadState.Normal;
        }


        #endregion

    }
}