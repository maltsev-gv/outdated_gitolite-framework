using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using JetBrains.Annotations;

namespace Resto.Framework.Data
{
    public class EntitiesRegistryBase
    {
        private static readonly Dictionary<string, Type> classes = new Dictionary<string, Type>();
        private static readonly Dictionary<Type, string> classNames = new Dictionary<Type, string>();

        static EntitiesRegistryBase()
        {
            AddType(typeof(Pair));
        }

        public static void AddType(Type type)
        {
            var className = ComputeClassName(type);
            AddType(type, className);
        }

        public static void AddType(Type type, string className)
        {
            classes[className] = type;
            classNames[type] = className;
        }

        public static void AddTypeWithFullName(Type type)
        {
            AddType(type, type.FullName);
        }

        public static void AddTypeWithFullName<T>()
        {
            AddTypeWithFullName(typeof(T));
        }

        public static Type GetType(string className)
        {
            Type type;
            if (classes.TryGetValue(className, out type))
            {
                return type;
            }

            type = Type.GetType(className);
            if (type == null)
            {
                throw new ArgumentException("Undefined class name: " + className);
            }
            return type;
        }

        public static string GetClassName(Type type)
        {
            string className;
            if (classNames.TryGetValue(type, out className))
            {
                return className;
            }

            if (type.IsGenericType && classNames.ContainsKey(type.GetGenericTypeDefinition()))
            {
                return classNames[type.GetGenericTypeDefinition()];
            }

            var assemblyName = type.Assembly.FullName;
            return type.FullName + (assemblyName != null ? ", " + assemblyName.Substring(0, assemblyName.IndexOf(",")) : string.Empty);
        }

        private static string ComputeClassName([NotNull] ICustomAttributeProvider type)
        {
            var attribute = type.GetCustomAttributes(typeof(DataClassAttribute), false)
                .Cast<DataClassAttribute>()
                .FirstOrDefault();

            if (attribute != null)
                return attribute.Name;
            throw new ArgumentException("Attribute [DataClass] must be defined for " + type);
        }

        public static Type[] Types
        {
            get
            {
                var types = new Type[classNames.Count];
                classNames.Keys.CopyTo(types, 0);
                return types;
            }
        }

    }

}