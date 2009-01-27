using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Xml;
using JetBrains.Annotations;
using Resto.Framework.Common;
using Resto.Framework.Data;

namespace Resto.Framework.Xml
{
    public class CompoundConverter : ITypeConverter
    {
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
        internal class FieldInfoEx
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
            internal object GetValue(object obj)
            {
                return getValue(obj, false, false);
            }

            /// <summary>
            /// Установить значение поля
            /// </summary>
            /// <param name="obj">Объект, содержащий поле</param>
            /// <param name="value">Значение поля</param>
            internal void SetValue(object obj, object value)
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

        private static readonly object notFoundValue = new object();

        private readonly Type type;
        private readonly XmlCompoundHelper helper;
        private readonly List<FieldInfoEx> fields;
        private readonly object[] valuesPrototype;
        public static readonly FieldInfo idField = typeof(Entity).GetField("id", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        private readonly ConstructorInfo cons;
        private readonly bool isEntity;
        private readonly bool isPersistedEntity;

        public CompoundConverter(Type type)
        {
            this.type = type;

            cons = type.GetConstructor(
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.Instance,
                null,
                Type.EmptyTypes,
                null);

            if (cons == null)
            {
                cons = type.GetConstructor(Type.EmptyTypes);
            }

            if (cons == null) throw new ConverterException("Unable to find default constructor for " + type);
            fields = new List<FieldInfoEx>();

            helper = new XmlCompoundHelper(type.ToString());

            for (Type baseType = type; baseType != typeof(object); baseType = baseType.BaseType)
            {
                FieldInfo[] baseFields = baseType.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                foreach (FieldInfo field in baseFields)
                {                    
                    if (field.GetCustomAttributes(typeof(Transient), false).Length == 0)
                    {
                        if (!field.IsStatic)
                        {
                            if (!field.FieldType.IsSubclassOf(typeof(Delegate)))
                            {
                                fields.Add(new FieldInfoEx(field));
                                if (field.GetCustomAttributes(typeof(HasDefaultValue), true).Length > 0)
                                {
                                    helper.AddOptionalElement(field.Name);
                                }
                                if (field.GetCustomAttributes(typeof(NotNullAttribute), true).Length > 0)
                                {
                                    helper.AddNotNullElement(field.Name);
                                }
                                helper.AddElement(field.Name, field.FieldType);
                            }
                        }
                    }
                }
            }

            isPersistedEntity = typeof(PersistedEntity).IsAssignableFrom(type);
            isEntity = typeof(Entity).IsAssignableFrom(type);

            valuesPrototype = new object[helper.Count];
            for (int i = 0; i < valuesPrototype.Length; i++)
                valuesPrototype[i] = notFoundValue;

        }

        public void WriteElementContent(XmlTextWriter writer, object value, bool byValue, WriteContext context)
        {
            if (isPersistedEntity && !byValue)
            {
                PersistedEntity entity = (PersistedEntity)value;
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
                        if (context.ChildEntities.ContainsKey(id))
                        {
                            //Do not save child entity content twice
                            return;
                        }
                        else
                        {
                            context.ChildEntities[id] = entity;
                        }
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

        public object ReadElementContent(XmlTextReader reader, bool byValue, EntitiesCache context)
        {
            if (!byValue && isPersistedEntity)
            {
                string idStr = (string)XMLConverter.GetConverter(typeof(string)).ReadElementContent(reader, false, context);
                Guid id = GuidGenerator.ParseGuid(idStr);
                return context.GetPersistedEntity(id, type);
            }
            else
            {
                object obj;
                Guid? id = null;
                if (isEntity)
                {
                    string idStr = reader.GetAttribute("eid");
                    if (idStr == null) throw new ConverterException("Attribute eid not specified for entity. Type: " + type);
                    id = GuidGenerator.ParseGuid(idStr);
                }
                if (isPersistedEntity)
                {
                    obj = context.CreatePersistedEntity(id.Value, type);
                }
                else if (isEntity)
                {
                    if (context.ChildEntities.ContainsKey(id.Value))
                    {
                        //Child entity was already parsed
                        //Skipping xml content to next close tag
                        if (!reader.IsEmptyElement)
                        {
                            while (reader.Read() && reader.NodeType != XmlNodeType.EndElement)
                            {
                                switch (reader.NodeType)
                                {
                                    case XmlNodeType.Text:
                                    case XmlNodeType.CDATA:
                                        throw new ConverterException("Unexpected content in reference field: " + reader.Name + " id: " + id);
                                    case XmlNodeType.Element:
                                        throw new ConverterException("Unexpected element in reference field: " + reader.Name + " id: " + id);
                                }
                            }
                        }
                        return context.ChildEntities[id.Value];
                    }
                    else
                    {
                        //Creating child entity and saving it in context
                        obj = ConstructObject();
                        Entity e = (Entity)obj;
                        idField.SetValue(e, id);
                        if (id.Value != Guid.Empty || !context.SaveZeroChildEntities)
                        {
                            context.ChildEntities[id.Value] = e;
                        }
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
                }
                return obj;
            }
        }

        public void ReadObject(EntitiesCache context, object obj, XmlTextReader reader)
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

        public string ObjectToString(object value, int depth)
        {
            if (depth == 0)
            {
                if (value is Entity)
                {
                    return GuidGenerator.FormatGuid(((Entity)value).Id);
                }
                else
                {
                    return value.GetType().Name + "@" + value.GetHashCode();
                }
            }
            else
            {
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
                        fieldStr = GuidGenerator.FormatGuid(((Entity)fieldValue).Id);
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
        }

        public object ConstructObject()
        {
            return cons.Invoke(new Object[0]);
        }
    }

}