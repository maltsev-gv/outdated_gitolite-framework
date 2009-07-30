using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Windows;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    /// <summary>
    /// Вспомогательный класс для подписки на изменение и регистрации <see cref="DependencyProperty"/>.
    /// </summary>
    public static class DependencyPropertyHelper
    {
        #region Subcription Methods
        public static void AddValueChanged(this DependencyProperty dp, DependencyObject obj, EventHandler handler)
        {
            DependencyPropertyDescriptor.FromProperty(dp, dp.OwnerType).AddValueChanged(obj, handler);
        }

        public static void RemoveValueChanged(this DependencyProperty dp, DependencyObject obj, EventHandler handler)
        {
            DependencyPropertyDescriptor.FromProperty(dp, dp.OwnerType).RemoveValueChanged(obj, handler);
        }

        public static void SubscribeToNewUnsubscribeFromOldHandlers<T>(
            DependencyPropertyChangedEventArgs args, NotifyCollectionChangedEventHandler handler,
            params Func<T, INotifyCollectionChanged>[] props)
        {
            if (args.OldValue != null)
                props.ForEach(prop => prop((T)args.OldValue).CollectionChanged -= handler);
            if (args.NewValue != null)
                props.ForEach(prop => prop((T)args.NewValue).CollectionChanged += handler);
        }
        #endregion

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
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata)"/>
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty Register<TDepObj, TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.Register(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj));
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
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty Register<TDepObj, TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression,
                                                                  [NotNull] PropertyMetadata metadata)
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
        /// <seealso cref="Register{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata)"/>
        public static DependencyProperty Register<TDepObj, TProp>([NotNull] Expression<Func<TDepObj, TProp>> expression,
                                                                  [NotNull] PropertyMetadata metadata,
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
        /// <seealso cref="RegisterReadOnly{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyMetadata metadata) where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");
            if (metadata == null)
                throw new ArgumentNullException("metadata");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj), metadata);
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
        /// <seealso cref="RegisterReadOnly{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata)"/>
        public static DependencyPropertyKey RegisterReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyMetadata metadata,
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
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata)"/>
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty RegisterAttached<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression)
            where TDepObj : DependencyObject
        {
            if (expression == null)
                throw new ArgumentNullException("expression");

            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterAttached(memberExpr.Member.Name, typeof(TProp), typeof(TDepObj));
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
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyProperty RegisterAttached<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyMetadata metadata) where TDepObj : DependencyObject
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
        /// <seealso cref="RegisterAttached{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata)"/>
        public static DependencyProperty RegisterAttached<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyMetadata metadata, [NotNull] ValidateValueCallback validateValueCallback)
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
        /// <seealso cref="RegisterAttachedReadOnly{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata,System.Windows.ValidateValueCallback)"/>
        public static DependencyPropertyKey RegisterAttachedReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyMetadata metadata) where TDepObj : DependencyObject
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
        /// <seealso cref="RegisterAttachedReadOnly{TDepObj,TProp}(System.Linq.Expressions.Expression{System.Func{TDepObj,TProp}},System.Windows.PropertyMetadata)"/>
        public static DependencyPropertyKey RegisterAttachedReadOnly<TDepObj, TProp>(
            [NotNull] Expression<Func<TDepObj, TProp>> expression,
            [NotNull] PropertyMetadata metadata, [NotNull] ValidateValueCallback validateValueCallback)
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
    }
}
