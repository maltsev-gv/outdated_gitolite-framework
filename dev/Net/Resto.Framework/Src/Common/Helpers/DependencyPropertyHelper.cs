using System;
using System.Linq.Expressions;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Типизированный вспомогательный класс для подписки на изменение и регистрации <see cref="DependencyProperty"/>.
    /// </summary>
    public static class DependencyPropertyHelper<TDepObj> where TDepObj : DependencyObject
    {
        #region Register
        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.Register{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.Register{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty Register<TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            return DependencyPropertyHelper.Register(expression);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type,System.Windows.PropertyMetadata)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.Register{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}})"/>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.Register{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty Register<TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression,
                                                                  [NotNull] HandleChangesPropertyMetadata metadata)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            return DependencyPropertyHelper.Register(expression, metadata);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.</param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type,System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.Register{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}})"/>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.Register{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        public static DependencyProperty Register<TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression,
                                                         [NotNull] HandleChangesPropertyMetadata metadata,
                                                         [NotNull] ValidateValueCallback validateValueCallback)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");
            if (validateValueCallback == null)
                throw new ArgumentNullException("validateValueCallback");

            return DependencyPropertyHelper.Register(expression, metadata, validateValueCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            return DependencyPropertyHelper.Register(expression, propertyChangedCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] Action<TDepObj, DpChangedEventArgs<TProp>> propertyChangedCallback)
        {
            PropertyChangedCallback callback =
                (o, e) => propertyChangedCallback((TDepObj)o, new DpChangedEventArgs<TProp>(e));
            return DependencyPropertyHelper.Register(expression, callback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue, [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue, propertyChangedCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue,
            [NotNull] Action<TDepObj, DpChangedEventArgs<TProp>> propertyChangedCallback)
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");

            PropertyChangedCallback callback =
                (o, e) => propertyChangedCallback((TDepObj)o, new DpChangedEventArgs<TProp>(e));
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue, callback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="flags">
        /// Настройки для метаднных, передаваемые в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue, FrameworkPropertyMetadataOptions flags)
        {
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue, flags));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue,
            PropertyChangedCallback propertyChangedCallback,
            CoerceValueCallback coerceValueCallback)
        {
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue, propertyChangedCallback, coerceValueCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue,
            Action<TDepObj, DpChangedEventArgs<TProp>> propertyChangedCallback,
            CoerceValueCallback coerceValueCallback)
        {
            PropertyChangedCallback callback =
                (o, e) => propertyChangedCallback((TDepObj)o, new DpChangedEventArgs<TProp>(e));
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue, callback, coerceValueCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue)
        {
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            [NotNull] Action<TDepObj, DpChangedEventArgs<TProp>> propertyChangedCallback,
            [NotNull] ValidateValueCallback validateValueCallback)
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");

            PropertyChangedCallback callback =
                (o, e) => propertyChangedCallback((TDepObj)o, new DpChangedEventArgs<TProp>(e));
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue, callback), validateValueCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="flags">
        /// Настройки для метаднных, передаваемые в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            FrameworkPropertyMetadataOptions flags,
            [NotNull] ValidateValueCallback validateValueCallback)
        {
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue, flags), validateValueCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue, [NotNull] ValidateValueCallback validateValueCallback)
        {
            return Register(expression, new HandleChangesPropertyMetadata(defaultValue), validateValueCallback);
        }
        #endregion

        #region Register Read Only
        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.RegisterReadOnly(string,System.Type,System.Type,System.Windows.PropertyMetadata)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterReadOnly{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            return DependencyPropertyHelper.RegisterReadOnly(expression, metadata);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.</param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.RegisterReadOnly(string,System.Type,System.Type,System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterReadOnly{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        public static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata,
            [NotNull] ValidateValueCallback validateValueCallback)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");
            if (validateValueCallback == null)
                throw new ArgumentNullException("validateValueCallback");

            return DependencyPropertyHelper.RegisterReadOnly(expression, metadata, validateValueCallback);
        }


        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression)
        {
            return DependencyPropertyHelper.RegisterReadOnly(expression);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue)
        {
            return DependencyPropertyHelper.RegisterReadOnly(expression, defaultValue);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue, [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            return DependencyPropertyHelper.RegisterReadOnly(expression, defaultValue, propertyChangedCallback);
        }

        public static DependencyPropertyKey RegisterReadOnly<TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue, [NotNull] PropertyChangedCallback propertyChangedCallback, [NotNull] CoerceValueCallback coerceValueCallback)
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");
            if (coerceValueCallback == null)
                throw new ArgumentNullException("coerceValueCallback");

            var metadata = new HandleChangesPropertyMetadata(defaultValue, propertyChangedCallback, coerceValueCallback);
            return DependencyPropertyHelper.RegisterReadOnly(expression, metadata);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] Action<TDepObj, DpChangedEventArgs<TProp>> propertyChangedCallback)
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");

            PropertyChangedCallback callback = (o, e) => propertyChangedCallback((TDepObj)o, new DpChangedEventArgs<TProp>(e));
            return DependencyPropertyHelper.RegisterReadOnly(expression, new HandleChangesPropertyMetadata(default(TProp), callback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            [NotNull] Action<TDepObj, DpChangedEventArgs<TProp>> propertyChangedCallback)
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");

            PropertyChangedCallback callback =
                (o, e) => propertyChangedCallback((TDepObj)o, new DpChangedEventArgs<TProp>(e));
            return DependencyPropertyHelper.RegisterReadOnly(expression, new HandleChangesPropertyMetadata(defaultValue, callback));
        }
        #endregion

        #region Register Attached
        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterAttached{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterAttached{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty RegisterAttached<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            return DependencyPropertyHelper.RegisterAttached(expression);
        }

        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type,System.Windows.PropertyMetadata)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterAttached{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}})"/>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterAttached{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty RegisterAttached<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            return DependencyPropertyHelper.RegisterAttached(expression, metadata);
        }

        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.</param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type,System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterAttached{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}})"/>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterAttached{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        public static DependencyProperty RegisterAttached<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata, [NotNull] ValidateValueCallback validateValueCallback)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");
            if (validateValueCallback == null)
                throw new ArgumentNullException("validateValueCallback");

            return DependencyPropertyHelper.RegisterAttached(expression, metadata, validateValueCallback);
        }
        #endregion

        #region Register Attached Read Only
        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyPropertyKey"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.RegisterAttachedReadOnly(string,System.Type,System.Type,System.Windows.PropertyMetadata)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterAttachedReadOnly{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyPropertyKey RegisterAttachedReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            return DependencyPropertyHelper.RegisterAttachedReadOnly(expression, metadata);
        }

        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyPropertyKey"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.</param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.RegisterAttachedReadOnly(string,System.Type,System.Type,System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>.
        /// </remarks>
        /// <seealso cref="DependencyPropertyHelper{TDepObj}.RegisterAttachedReadOnly{TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        public static DependencyPropertyKey RegisterAttachedReadOnly<TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata, [NotNull] ValidateValueCallback validateValueCallback)
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");
            if (validateValueCallback == null)
                throw new ArgumentNullException("validateValueCallback");

            return DependencyPropertyHelper.RegisterAttachedReadOnly(expression, metadata, validateValueCallback);
        }
        #endregion
    }

    /// <summary>
    /// Вспомогательный класс для подписки на изменение и регистрации <see cref="DependencyProperty"/>.
    /// </summary>
    public static class DependencyPropertyHelper
    {
        #region Register
        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type)"/>.
        /// </remarks>
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty Register<TDepObj, TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.Register(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), GetDefaultPropertyMetadata<TProp>());
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type,System.Windows.PropertyMetadata)"/>.
        /// </remarks>
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}})"/>
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty Register<TDepObj, TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression,
                                                                  [NotNull] HandleChangesPropertyMetadata metadata)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.Register(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), metadata);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.</param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type,System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>.
        /// </remarks>
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}})"/>
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        public static DependencyProperty Register<TDepObj, TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression,
                                                                  [NotNull] HandleChangesPropertyMetadata metadata,
                                                                  [NotNull] ValidateValueCallback validateValueCallback)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");
            if (validateValueCallback == null)
                throw new ArgumentNullException("validateValueCallback");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.Register(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), metadata,
                                               validateValueCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.Register(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), GetDefaultPropertyMetadata<TProp>(propertyChangedCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] Action<TDepObj, DpChangedEventArgs<TProp>> propertyChangedCallback)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            PropertyChangedCallback callback =
                (o, e) => propertyChangedCallback((TDepObj)o, new DpChangedEventArgs<TProp>(e));
            return DependencyProperty.Register(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), GetDefaultPropertyMetadata<TProp>(callback));
        }
        #endregion

        #region Register Read Only
        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), GetDefaultPropertyMetadata<TProp>());
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.RegisterReadOnly(string,System.Type,System.Type,System.Windows.PropertyMetadata)"/>.
        /// </remarks>
        /// <seealso cref="RegisterReadOnly{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), metadata);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), new HandleChangesPropertyMetadata(defaultValue));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue, PropertyChangedCallback propertyChangedCallback)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj),
                new HandleChangesPropertyMetadata(defaultValue, propertyChangedCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="HandleChangesPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        public static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression, TProp defaultValue, Action<TDepObj, DpChangedEventArgs<TProp>> propertyChangedCallback)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            PropertyChangedCallback callback =
                (o, e) => propertyChangedCallback((TDepObj)o, new DpChangedEventArgs<TProp>(e));
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj),
                new HandleChangesPropertyMetadata(defaultValue, callback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.</param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.RegisterReadOnly(string,System.Type,System.Type,System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>.
        /// </remarks>
        /// <seealso cref="RegisterReadOnly{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        public static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata,
            [NotNull] ValidateValueCallback validateValueCallback)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");
            if (validateValueCallback == null)
                throw new ArgumentNullException("validateValueCallback");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), metadata,
                                                       validateValueCallback);
        }
        #endregion

        #region Register Attached
        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type)"/>.
        /// </remarks>
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty RegisterAttached<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterAttached(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), GetDefaultPropertyMetadata<TProp>());
        }

        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type,System.Windows.PropertyMetadata)"/>.
        /// </remarks>
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}})"/>
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty RegisterAttached<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterAttached(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), metadata);
        }

        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyProperty"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyProperty"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.</param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.Register(string,System.Type,System.Type,System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>.
        /// </remarks>
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}})"/>
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        public static DependencyProperty RegisterAttached<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata, [NotNull] ValidateValueCallback validateValueCallback)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");
            if (validateValueCallback == null)
                throw new ArgumentNullException("validateValueCallback");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterAttached(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), metadata,
                                                       validateValueCallback);
        }
        #endregion

        #region Register Attached Read Only
        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyPropertyKey"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.RegisterAttachedReadOnly(string,System.Type,System.Type,System.Windows.PropertyMetadata)"/>.
        /// </remarks>
        /// <seealso cref="RegisterAttachedReadOnly{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyPropertyKey RegisterAttachedReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterAttachedReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj),
                                                               metadata);
        }

        /// <summary>
        /// Регистрирует прикрепляемое <see cref="DependencyPropertyKey"/> типа <typeparamref name="TProp"/>
        /// с владельцем типа <typeparamref name="TDepObj"/> и метаданными <param name="metadata"/>.
        /// </summary>
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <param name="expression">
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.</param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        /// <remarks>
        /// Для регистрации используется <see cref="DependencyProperty.RegisterAttachedReadOnly(string,System.Type,System.Type,System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>.
        /// </remarks>
        /// <seealso cref="RegisterAttachedReadOnly{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},HandleChangesPropertyMetadata)"/>
        public static DependencyPropertyKey RegisterAttachedReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata, [NotNull] ValidateValueCallback validateValueCallback)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");
            if (validateValueCallback == null)
                throw new ArgumentNullException("validateValueCallback");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterAttachedReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj),
                                                               metadata, validateValueCallback);
        }
        #endregion

        private static PropertyMetadata GetDefaultPropertyMetadata<TProp>()
        {
            var type = typeof(TProp);
            return new HandleChangesPropertyMetadata(type.IsValueType ? Activator.CreateInstance(type) : null);
        }

        private static HandleChangesPropertyMetadata GetDefaultPropertyMetadata<TProp>(PropertyChangedCallback propertyChangedCallback)
        {
            var type = typeof(TProp);
            return new HandleChangesPropertyMetadata(type.IsValueType ? Activator.CreateInstance(type) : null, propertyChangedCallback);
        }
    }
}
