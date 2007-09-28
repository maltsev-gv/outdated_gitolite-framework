using System.Reflection;

namespace Resto.Framework.UI.Common
{
    /// <summary>
    /// Класс для минимизации кода простейших обращений к объектам через Reflection
    /// (получение/установка свойств, вызов методов)
    /// </summary>
    public static class ReflectionHelper
    {
        /// <summary>
        /// Получить значение свойства
        /// </summary>
        /// <param name="obj">объект содержащий свойство</param>
        /// <param name="propName">название свойства</param>
        /// <param name="prms">параметры вызова (например, для индексаторов)</param>
        /// <returns>значение свойства</returns>
        public static object GetProperty(object obj, string propName, params object[] prms)
        {
            return obj.GetType().InvokeMember(propName, BindingFlags.GetProperty, null, obj, prms);
        }

        /// <summary>
        /// Установить значение свойства
        /// </summary>
        /// <param name="obj">объект содрежащий свойство</param>
        /// <param name="propName">название свойства</param>
        /// <param name="value">значение свойства</param>
        public static void SetProperty(object obj, string propName, object value)
        {
            obj.GetType().InvokeMember(propName, BindingFlags.SetProperty, null, obj, new object[1] { value });
        }

        /// <summary>
        /// Вызвать метод
        /// </summary>
        /// <param name="obj">объект содержащий метод</param>
        /// <param name="methodName">название метода</param>
        /// <param name="prms">параметры метода</param>
        /// <returns>результат выполнения</returns>
        public static object CallMethod(object obj, string methodName, params object[] prms)
        {
            return obj.GetType().InvokeMember(methodName, BindingFlags.InvokeMethod, null, obj, prms);
        }
    }
}