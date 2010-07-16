using System;
using System.Windows;
using System.Linq.Expressions;
using JetBrains.Annotations;
using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common.DependencyTracking
{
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
}