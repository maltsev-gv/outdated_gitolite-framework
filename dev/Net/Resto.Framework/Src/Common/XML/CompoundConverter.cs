using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Data;
using Resto.Framework.Properties;

namespace Resto.Framework.Xml
{
    public delegate object CreateInstanceDelegate(Type type);

    public class CompoundConverter : ITypeConverter
    {
        #region Делегаты для проверки PersistedEntity.

        // Делегат по умолчанию для проверки PersistedEntity.
        private static readonly Action<PersistedEntity> defaultPersistedEntityCheck = entity => { };

        // Перегруженный делегат для проверки PersistedEntity.
        private static Action<PersistedEntity> overridedPersistedEntityCheck;

        #endregion Делегаты для проверки PersistedEntity.

        #region Оптимизация чтения/записи данных в объекты

        // Делегат для доступа к RtFieldInfo.GetValue
        internal delegate object GetValueDelegate(object obj, bool doVisibilityCheck, 
            bool doCheckConsistency);

        // Делегат для доступа к RtFieldInfo.SetValue
        internal delegate void SetValueDelegate(
            object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture,
            bool doVisibilityCheck, bool doCheckConsistency);
        
        /// <summary>
        /// Вспомогательный класс для быстрого чтения / записи полей объектов через Reflection.
        /// В отличие от стандартной реализации (MemberInfo.GetValue / SetValue), 
        /// отключает проверки видимости поля для вызывающего поля и консистентного состояния объекта, 
        /// что дает прирост скорости ~25..30%
        /// </summary>
        public class FieldInfoEx
        {
            // Исходное MemberInfo 
            private readonly FieldInfo fieldInfo;
            // Делегат получения значения поля
            private readonly GetValueDelegate getValue;
            // Делегат установки значения поля
            private readonly SetValueDelegate setValue;
            // Binder по умолчанию (оптимизировать так оптимизировать :))
            private readonly Binder binder = Type.DefaultBinder;

            /// <summary>
            /// Конструктор инстанса
            /// </summary>
            /// <param name="fi">FieldInfo с которым будут осуществляться операции</param>
            internal FieldInfoEx(FieldInfo fi)
            {
                // Запоминаем FieldInfo
                fieldInfo = fi;
                // Получаем делегат для чтения значения
                getValue = (GetValueDelegate)Delegate.CreateDelegate(
                    typeof(GetValueDelegate), fi, "InternalGetValue");
                // Получаем делегат для записи значения
                setValue = (SetValueDelegate)Delegate.CreateDelegate(
                    typeof(SetValueDelegate), fi, "InternalSetValue");
            }

            /// <summary>
            /// Получить значения поля
            /// </summary>
            /// <param name="obj">Объект, содержащий поле</param>
            /// <returns>Значение поля</returns>
            public object GetValue(object obj)
            {
                return getValue(obj, false, false);
            }

            /// <summary>
            /// Установить значение поля
            /// </summary>
            /// <param name="obj">Объект, содержащий поле</param>
            /// <param name="value">Значение поля</param>
            public void SetValue(object obj, object value)
            {
                setValue(obj, value, BindingFlags.Default, binder, null, false, false);
            }

            /// <summary>
            /// Название поля
            /// </summary>
            internal string Name
            {
                get { return fieldInfo.Name; }
            }

        }
        #endregion

        #region consts

        private static CreateInstanceDelegate defaultCreateInstance = type => Activator.CreateInstance(type, true);

        public static readonly CreateInstanceDelegate CreateUninitializedInstance = FormatterServices.GetUninitializedObject;

        #endregion

        private static readonly object notFoundValue = new object();

        private readonly Type type;
        private readonly XmlCompoundHelper helper;
        private readonly List<FieldInfoEx> fields;
        private readonly object[] valuesPrototype;
        private readonly bool isEntity;
        private readonly bool isPersistedEntity;

        private readonly CreateInstanceDelegate createInstance;

        public static readonly FieldInfoEx idField;
        private static readonly ITypeConverter stringConverter;

        private static readonly Dictionary<Type, List<FieldInfo>> typesWithIgnoredFields = new Dictionary<Type, List<FieldInfo>>();
        private static readonly Dictionary<Type, CreateInstanceDelegate> typesWithOverridedCreateInstance = new Dictionary<Type, CreateInstanceDelegate>();

        static CompoundConverter()
        {
            stringConverter = XMLConverter.GetConverter(typeof (string));
            idField = new FieldInfoEx(typeof (Entity).GetField("id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic));
        }

        /// <summary>
        /// Инициализация делегата для проверки PersistedEntity.
        /// </summary>
        /// <param name="check"></param>
        public static void OverridePersistedEntityCheck(Action<PersistedEntity> check)
        {
            overridedPersistedEntityCheck = check;
        }

        /// <summary>
        /// Делегат для проверки PersistedEntity.
        /// </summary>
        private static Action<PersistedEntity> PersistedEntityCheck
        {
            get { return overridedPersistedEntityCheck ?? defaultPersistedEntityCheck; }
        }        

        /// <summary>
        /// Указать поле, которое будет игнорироваться при сериализации/десериализации
        /// </summary>
        /// <param name="type">Тип</param>
        /// <param name="field">Поле</param>
        public static void RegisterIgnoredFieldForType(Type type, FieldInfo field)
        {
            if (!typesWithIgnoredFields.ContainsKey(type))
            {
                typesWithIgnoredFields[type] = new List<FieldInfo>();
            }
            typesWithIgnoredFields[type].Add(field);
        }

        /// <summary>
        /// Установить метод для создания экземпляров всех типов
        /// </summary>
        /// <param name="createInstanceDelegate">Метод создания экземпляра</param>
        public static void SetDefaultCreateInstanceDelegate(CreateInstanceDelegate createInstanceDelegate)
        {
            defaultCreateInstance = createInstanceDelegate;    
        }

        /// <summary>
        /// Устновить метод, для создания экземпляров конкретного типа
        /// </summary>
        /// <param name="type">Тип</param>
        /// <param name="createInstanceDelegate">Метод создания экземпляра</param>
        public static void SetCreateInstanceDelegateForType(Type type, CreateInstanceDelegate createInstanceDelegate)
        {
            typesWithOverridedCreateInstance[type] = createInstanceDelegate;
        }

        public CompoundConverter(Type type)
        {
            this.type = type;

            fields = new List<FieldInfoEx>();

            
            // сразу определяем, какой метод будет использоваться для создания экземпляров
            createInstance = typesWithOverridedCreateInstance.ContainsKey(type) 
                ? typesWithOverridedCreateInstance[type] 
                : defaultCreateInstance;

            helper = new XmlCompoundHelper(type.ToString());

            List<FieldInfo> ignoredFields = typesWithIgnoredFields.ContainsKey(type)
                                                ? typesWithIgnoredFields[type]
                                                : null;

            for (Type baseType = type; baseType != typeof(object); baseType = baseType.BaseType)
            {
                FieldInfo[] baseFields = baseType.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                foreach (FieldInfo field in baseFields)
                {
                    if (field.IsStatic)
                        continue;

                    if (field.FieldType.IsSubclassOf(typeof(Delegate)))
                        continue;
                   
                    if (field.GetCustomAttributes(typeof(Transient), false).Length > 0)
                        continue;

                    if ((ignoredFields != null) && (ignoredFields.Contains(field)))
                        continue;

                    fields.Add(new FieldInfoEx(field));

                    if (field.GetCustomAttributes(typeof (HasDefaultValue), true).Length > 0)
                    {
                        helper.AddOptionalElement(field.Name);
                    }
                    if (field.GetCustomAttributes(typeof (NotNullAttribute), true).Length > 0)
                    {
                        helper.AddNotNullElement(field.Name);
                    }
                    helper.AddElement(field.Name, field.FieldType);
                }
            }

            isPersistedEntity = typeof(PersistedEntity).IsAssignableFrom(type);
            isEntity = typeof(Entity).IsAssignableFrom(type);

            valuesPrototype = new object[helper.Count];
            for (int i = 0; i < valuesPrototype.Length; i++)
                valuesPrototype[i] = notFoundValue;

        }


        public virtual void WriteElementContent(XmlWriter writer, object value, bool byValue, WriteContext context)
        {
            if (isPersistedEntity && !byValue)
            {
                PersistedEntity entity = (PersistedEntity)value;
                // проверяется, содержится ли объект в кэше
                PersistedEntityCheck(entity);
                String idStr = GuidGenerator.FormatGuid(entity.Id);
                writer.WriteString(idStr);
            }
            else
            {
                if (isEntity)
                {
                    Entity entity = (Entity)value;
                    Guid id = entity.Id;
                    String idStr = GuidGenerator.FormatGuid(id);
                    writer.WriteAttributeString("eid", idStr);

                    if (!isPersistedEntity && (id != Guid.Empty || !context.SaveZeroChildEntities))
                    {
                        if (context.ContainsChildEntity(id))
                        {
                            //Do not save child entity content twice
                            return;
                        }
                        context.SetChildEntity(id, entity);
                    }
                }
                WriteContext childContext = isPersistedEntity ? context.CreateNew() : context;

                object[] values = new object[fields.Count];
                for (int i = 0; i < fields.Count; i++)
                {
                    FieldInfoEx field = fields[i];
                    values[i] = field.GetValue(value);
                }

                helper.Write(writer, values, byValue, childContext);
            }
        }

        public object ReadElementContent(XmlReader reader, bool byValue, EntitiesCache context)
        {
            if (!byValue && isPersistedEntity)
            {
                string idStr = (string)stringConverter.ReadElementContent(reader, false, context);
                Guid id = GuidGenerator.ParseGuid(idStr);
                return context.GetPersistedEntity(id, type);
            }
            else
            {
                object obj;
                Guid id = Guid.Empty;
                if (isEntity)
                {
                    string idStr = reader.GetAttribute("eid");
                    if (idStr == null) throw new ConverterException("Attribute eid not specified for entity. Type: " + type);
                    id = GuidGenerator.ParseGuid(idStr);
                }
                if (isPersistedEntity)
                {
                    obj = context.CreatePersistedEntity(id, type);
                }
                else if (isEntity)
                {
                    if (context.ContainsChildEntity(id))
                    {
                        //Child entity was already parsed
                        //Skipping xml content to next close tag
                        if (!reader.IsEmptyElement)
                        {

                            while (reader.Read())
                            {
                                XmlNodeType nodeType = reader.NodeType;
                                if (nodeType == XmlNodeType.EndElement) break;
                                switch (nodeType)
                                {
                                    case XmlNodeType.Text:
                                    case XmlNodeType.CDATA:
                                        throw new ConverterException("Unexpected content in reference field: " +
                                                                     reader.Name + " id: " + id);
                                    case XmlNodeType.Element:
                                        throw new ConverterException("Unexpected element in reference field: " +
                                                                     reader.Name + " id: " + id);
                                }
                            }
                        }
                        return context.GetChildEntity(id);
                    }
                    //Creating child entity and saving it in context
                    obj = ConstructObject();
                    Entity e = (Entity) obj;
                    idField.SetValue(e, id);
                    if (id != Guid.Empty || !context.SaveZeroChildEntities)
                    {
                        context.SetChildEntity(id, e);
                    }
                }
                else
                {
                    obj = ConstructObject();
                }
                EntitiesCache childContext = isPersistedEntity ? new AggregateEntitiesCache(context) : context;
                ReadObject(childContext, obj, reader);
                if (isPersistedEntity)
                {
                    PersistedEntity entity = (PersistedEntity)obj;
                    context.OnDeserialized(entity);
                    entity.AfterDeserialization();
                }
                return obj;
            }
        }

        public void ReadObject(EntitiesCache context, object obj, XmlReader reader)
        {
            object[] values = (object[])valuesPrototype.Clone();

            helper.Read(reader, context, values);

            for (int i = 0; i < fields.Count; i++)
            {
                FieldInfoEx field = fields[i];
                object value = values[i];
                if (value == notFoundValue) continue;
                field.SetValue(obj, value);
            }
        }

        public void ShallowCopy(object from, object to)
        {
            if (from.GetType() != type) throw new ConverterException("Invalid object type: " + from.GetType() + ". Expected: " + type);
            if (to.GetType() != type) throw new ConverterException("Invalid object type: " + to.GetType() + ". Expected: " + type);
            foreach (FieldInfoEx field in fields)
            {
                object fieldValue = field.GetValue(from);
                field.SetValue(to, fieldValue);
            }
        }

        /// <summary>
        /// Копирует значения полей.
        /// </summary>
        /// <param name="from">Источник.</param>
        /// <param name="to">Объект для присваивания.</param>
        /// <remarks>Тип объекта для присваивания значения должен совпадать с типом источника, либо тип источника должен быть 
        /// "присваиваемым" из него (например быть предком).</remarks>
        public void FieldsCopy(object from, object to)
        {
            if (from.GetType() != type) throw new ConverterException("Invalid object type: " + from.GetType() + ". Expected: " + type);
            if (to.GetType() != type && !type.IsAssignableFrom(to.GetType()))
                throw new ConverterException(string.Format("Invalid object type: {0}. Expected: {1} or it inheritor.", to.GetType(), type));
            foreach (FieldInfoEx field in fields)
            {
                object fieldValue = field.GetValue(from);
                field.SetValue(to, fieldValue);
            }
        }

        public string ObjectToString(object value, int depth)
        {
            if (depth == 0)
            {
                if (value is Entity)
                {
                    return GuidGenerator.FormatGuid(((Entity) value).Id);
                }
                return value.GetType().Name + "@" + value.GetHashCode();
            }
            StringBuilder builder = new StringBuilder();
            builder.Append("{");

            for (int i = 0; i < fields.Count; i++)
            {
                FieldInfoEx field = fields[i];
                object fieldValue = field.GetValue(value);
                if (i > 0) builder.Append(", ");
                builder.Append(field.Name);
                builder.Append(": ");
                string fieldStr;
                if (fieldValue is Entity)
                {
                    fieldStr = GuidGenerator.FormatGuid(((Entity) fieldValue).Id);
                }
                else
                {
                    fieldStr = XMLConverter.ObjectToString(fieldValue, depth - 1);
                }
                builder.Append(fieldStr);
                builder.Append("}");
            }

            return builder.ToString();
        }

        public object ConstructObject()
        {
            return createInstance(type);
        }
    }

}