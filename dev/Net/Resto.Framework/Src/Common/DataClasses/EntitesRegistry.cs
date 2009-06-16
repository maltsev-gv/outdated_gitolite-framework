using System;
using System.Collections.Generic;
using System.Reflection;

namespace Resto.Framework.Data
{
    public class EntitiesRegistryBase
    {
        private static readonly Dictionary<string, Type> classes = new Dictionary<string, Type>();
        private static readonly Dictionary<Type, string> classNames = new Dictionary<Type, string>();

        public static void AddType(Type type)
        {
            string className = ComputeClassName(type);
            AddType(type, className);
        }

        public static void AddType(Type type, string className)
        {
            classes[className] = type;
            classNames[type] = className;
        }

        public static Type GetType(string className)
        {
            if (!classes.ContainsKey(className))
            {
                Type type = Type.GetType(className);
                if (type == null)
                {
                    throw new ArgumentException("Undefined class name: " + className);
                }
                return type;
            }
            return classes[className];
        }

        public static string GetClassName(Type type)
        {
            if (classNames.ContainsKey(type))
            {
                return classNames[type];
            }
            else if (type.IsGenericType && classNames.ContainsKey(type.GetGenericTypeDefinition()))
            {
                return classNames[type.GetGenericTypeDefinition()];
            }
            else
            {
                string assemblyName = type.Assembly.FullName;
                return type.FullName + (assemblyName != null ? ", " + assemblyName.Substring(0, assemblyName.IndexOf(",")) : string.Empty);
            }
        }

        private static string ComputeClassName(ICustomAttributeProvider type)
        {
            object[] attrs = type.GetCustomAttributes(typeof(DataClass), false);
            foreach (object a in attrs)
            {
                if (a is DataClass)
                {
                    return ((DataClass)a).Name;
                }
            }
            throw new ArgumentException("Attribute [DataClass] must be defined for " + type);
        }

        public static Type[] Types
        {
            get
            {
                Type[] types = new Type[classNames.Count];
                classNames.Keys.CopyTo(types, 0);
                return types;
            }
        }

    }

}