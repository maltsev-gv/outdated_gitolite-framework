using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq.Expressions;
using System.Windows;
using JetBrains.Annotations;
using Resto.Framework.Common;
using DependencyPropertyHelper = Resto.Framework.Common.DependencyPropertyHelper;

namespace Resto.UnitTests.Framework.Common
{
    public abstract class ModelBase : DependencyObject
    {
        #region Register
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
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression)
            where TDepObj : ModelBase
        {
            return DependencyPropertyHelper.Register(expression, new HandleChangesPropertyMetadata());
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
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
            where TDepObj : ModelBase
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");

            return DependencyPropertyHelper.Register(expression, new HandleChangesPropertyMetadata(propertyChangedCallback));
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
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue)
            where TDepObj : ModelBase
        {
            return DependencyPropertyHelper.Register(expression, new HandleChangesPropertyMetadata(defaultValue));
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
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
            where TDepObj : ModelBase
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");

            return DependencyPropertyHelper.Register(expression, new HandleChangesPropertyMetadata(defaultValue, propertyChangedCallback));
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
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            [NotNull] CoerceValueCallback coerceValueCallback)
            where TDepObj : ModelBase
        {
            if (coerceValueCallback == null)
                throw new ArgumentNullException("coerceValueCallback");

            return DependencyPropertyHelper.Register(expression, new HandleChangesPropertyMetadata(defaultValue, FakePropertyChangedCallback, coerceValueCallback));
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
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            [NotNull] PropertyChangedCallback propertyChangedCallback,
            [NotNull] CoerceValueCallback coerceValueCallback)
            where TDepObj : ModelBase
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");
            if (coerceValueCallback == null)
                throw new ArgumentNullException("coerceValueCallback");

            return DependencyPropertyHelper.Register(expression, new HandleChangesPropertyMetadata(defaultValue, propertyChangedCallback, coerceValueCallback));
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
        /// <param name="metadata">
        /// Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
            where TDepObj : ModelBase
        {
            return DependencyPropertyHelper.Register(expression, metadata);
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
        /// <param name="metadata">
        /// Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.
        /// </param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata,
            [NotNull] ValidateValueCallback validateValueCallback)
            where TDepObj : ModelBase
        {
            return DependencyPropertyHelper.Register(expression, metadata, validateValueCallback);
        }
        #endregion

        #region RegisterReadOnly Read Only
        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression)
            where TDepObj : ModelBase
        {
            return DependencyPropertyHelper.RegisterReadOnly(expression, new HandleChangesPropertyMetadata());
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
            where TDepObj : ModelBase
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");

            return DependencyPropertyHelper.RegisterReadOnly(expression, new HandleChangesPropertyMetadata(propertyChangedCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyPropertyKey"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue)
            where TDepObj : ModelBase
        {
            return DependencyPropertyHelper.RegisterReadOnly(expression, new HandleChangesPropertyMetadata(defaultValue));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyPropertyKey"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
            where TDepObj : ModelBase
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");

            return DependencyPropertyHelper.RegisterReadOnly(expression, new HandleChangesPropertyMetadata(defaultValue, propertyChangedCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyPropertyKey"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            [NotNull] CoerceValueCallback coerceValueCallback)
            where TDepObj : ModelBase
        {
            if (coerceValueCallback == null)
                throw new ArgumentNullException("coerceValueCallback");

            return DependencyPropertyHelper.RegisterReadOnly(expression, new HandleChangesPropertyMetadata(defaultValue, FakePropertyChangedCallback, coerceValueCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyPropertyKey"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            TProp defaultValue,
            [NotNull] PropertyChangedCallback propertyChangedCallback,
            [NotNull] CoerceValueCallback coerceValueCallback)
            where TDepObj : ModelBase
        {
            if (propertyChangedCallback == null)
                throw new ArgumentNullException("propertyChangedCallback");
            if (coerceValueCallback == null)
                throw new ArgumentNullException("coerceValueCallback");

            return DependencyPropertyHelper.RegisterReadOnly(expression, new HandleChangesPropertyMetadata(defaultValue, propertyChangedCallback, coerceValueCallback));
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">
        /// Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata) where TDepObj : ModelBase
        {
            return DependencyPropertyHelper.RegisterReadOnly(expression, metadata);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TDepObj">Тип владельца регистрируемого <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типов
        /// <typeparamref name="TDepObj"/> и <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">
        /// Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.
        /// </param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata,
            [NotNull] ValidateValueCallback validateValueCallback)
            where TDepObj : ModelBase
        {
            return DependencyPropertyHelper.RegisterReadOnly(expression, metadata, validateValueCallback);
        }
        #endregion

        #region Helpers
        private static void FakePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        { }
        #endregion
    }

    /// <summary>
    /// Базовый класс для View Model.
    /// Предоставляет методы для регистрации <see cref="DependencyProperty"/>,
    /// позволяющие упростить регистрацию по сравнению
    /// с регистрацией с использованием методов из <see cref="DependencyProperty"/>.
    /// </summary>
    /// <typeparam name="T">
    /// Тип модели, используется при регистрации <see cref="DependencyProperty"/>
    /// методами <c>Register</c> и <c>RegisterReadOnly</c>.
    /// </typeparam>
    public abstract class ModelBase<T> : ModelBase where T : ModelBase<T>
    {
        #region Register
        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression)
        {
            return Register<T, TProp>(expression);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            return Register<T, TProp>(expression, propertyChangedCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            TProp defaultValue)
        {
            return Register<T, TProp>(expression, defaultValue);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            TProp defaultValue,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            return Register<T, TProp>(expression, defaultValue, propertyChangedCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            TProp defaultValue,
            [NotNull] CoerceValueCallback coerceValueCallback)
        {
            return Register<T, TProp>(expression, defaultValue, coerceValueCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyProperty"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyProperty"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            TProp defaultValue,
            [NotNull] PropertyChangedCallback propertyChangedCallback,
            [NotNull] CoerceValueCallback coerceValueCallback)
        {
            return Register<T, TProp>(expression, defaultValue, propertyChangedCallback, coerceValueCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">
        /// Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
        {
            return Register<T, TProp>(expression, metadata);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyProperty"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyProperty"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyProperty"/>.
        /// Используется для получения имени <see cref="DependencyProperty"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">
        /// Метаданные, используемые при регистрации <see cref="DependencyProperty"/>.
        /// </param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyProperty"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyProperty"/>.
        /// </returns>
        protected static DependencyProperty Register<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata,
            [NotNull] ValidateValueCallback validateValueCallback)
        {
            return Register<T, TProp>(expression, metadata, validateValueCallback);
        }
        #endregion

        #region Register Read Only
        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression)
        {
            return RegisterReadOnly<T, TProp>(expression);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            return RegisterReadOnly<T, TProp>(expression, propertyChangedCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyPropertyKey"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            TProp defaultValue)
        {
            return RegisterReadOnly<T, TProp>(expression, defaultValue);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyPropertyKey"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            TProp defaultValue,
            [NotNull] PropertyChangedCallback propertyChangedCallback)
        {
            return RegisterReadOnly<T, TProp>(expression, defaultValue, propertyChangedCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyPropertyKey"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            TProp defaultValue,
            [NotNull] CoerceValueCallback coerceValueCallback)
        {
            return RegisterReadOnly<T, TProp>(expression, defaultValue, coerceValueCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="defaultValue">
        /// Значения <see cref="DependencyPropertyKey"/> по умолчанию. Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="propertyChangedCallback">
        /// Делегат, вызываемый при изменении значения <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <param name="coerceValueCallback">
        /// Делегат, вызываемый при вызове <see cref="DependencyObject.CoerceValue"/> для <see cref="DependencyPropertyKey"/>.
        /// Передаётся в создаваемый <see cref="UIPropertyMetadata"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            TProp defaultValue,
            [NotNull] PropertyChangedCallback propertyChangedCallback,
            [NotNull] CoerceValueCallback coerceValueCallback)
        {
            return RegisterReadOnly<T, TProp>(expression, defaultValue, propertyChangedCallback, coerceValueCallback);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">
        /// Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.
        /// </param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata)
        {
            return RegisterReadOnly<T, TProp>(expression, metadata);
        }

        /// <summary>
        /// Регистрирует <see cref="DependencyPropertyKey"/>.
        /// </summary>
        /// <param name="expression">
        /// <typeparam name="TProp">Тип данных в регистрируемом <see cref="DependencyPropertyKey"/>.</typeparam>
        /// <see cref="MemberExpression"/>, обращающийся к свойству-обёртке над регистрируемым <see cref="DependencyPropertyKey"/>.
        /// Используется для получения имени <see cref="DependencyPropertyKey"/> и вывода типа <typeparamref name="TProp"/>.
        /// </param>
        /// <param name="metadata">
        /// Метаданные, используемые при регистрации <see cref="DependencyPropertyKey"/>.
        /// </param>
        /// <param name="validateValueCallback">Делегат, используемый для валидации значения <see cref="DependencyPropertyKey"/>.</param>
        /// <returns>
        /// Зарегистрированное <see cref="DependencyPropertyKey"/>.
        /// </returns>
        protected static DependencyPropertyKey RegisterReadOnly<TProp>(
            [NotNull] Expression<Func<T, TProp>> expression,
            [NotNull] HandleChangesPropertyMetadata metadata,
            [NotNull] ValidateValueCallback validateValueCallback)
        {
            return RegisterReadOnly<T, TProp>(expression, metadata, validateValueCallback);
        }
        #endregion
    }

    public class PropertyTestModel<TProperty> : ModelBase<PropertyTestModel<TProperty>>
    {
        public static readonly DependencyProperty DependencyProperty1 =
            Register(m => m.Property1);

        public TProperty Property1
        {
            get { return (TProperty)GetValue(DependencyProperty1); }
            set { SetValue(DependencyProperty1, value); }
        }

        public DependencyProperty DP1
        {
            get { return DependencyProperty1; }
        }

        public static readonly DependencyProperty DependencyProperty2 =
            Register(m => m.Property2);

        public TProperty Property2
        {
            get { return (TProperty)GetValue(DependencyProperty2); }
            set { SetValue(DependencyProperty2, value); }
        }

        public DependencyProperty DP2
        {
            get { return DependencyProperty2; }
        }
    }

    public class CollectionTestModel<TCollection, TCollectionItem>
        : ModelBase<CollectionTestModel<TCollection, TCollectionItem>>
        where TCollection : IList<TCollectionItem>, INotifyCollectionChanged
    {
        public TCollection Collection1 { get; set; }
        public TCollection Collection2 { get; set; }
    }

    public class ReferenceTestModel<TReference>
        : ModelBase<ReferenceTestModel<TReference>>
        where TReference : DependencyObject
    {
        public TReference Reference1 { get; set; }
        public TReference Reference2 { get; set; }
    }
}
