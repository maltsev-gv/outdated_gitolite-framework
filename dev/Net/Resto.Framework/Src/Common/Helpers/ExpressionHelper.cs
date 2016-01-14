using System;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Windows;
using System.Windows.Input;
using BLToolkit.Reflection.Emit;
using JetBrains.Annotations;
using Expression = System.Linq.Expressions.Expression;

namespace Resto.Framework.Common
{
    public static class ExpressionHelper
    {
        #region Constants

        private const string CommandSuffix = "Command";
        private const string EventSuffix = "Event";

        #endregion

        #region Parameterless Constructor

        public static Func<object> GetParameterlessCtorCall([NotNull] ConstructorInfo ctorInfo)
        {
            if (ctorInfo == null)
                throw new ArgumentNullException("ctorInfo");
            if (ctorInfo.GetParameters().Length > 0)
                throw new ArgumentException("ctorInfo has parameters", "ctorInfo");
            var ctor = Expression.New(ctorInfo);
            var cast = Expression.ConvertChecked(ctor, typeof (object));
            var lambda = Expression.Lambda(cast);
            return (Func<object>)lambda.Compile();
        }

        public static Func<T> GetParameterlessCtorCall<T>([NotNull] ConstructorInfo ctorInfo)
        {
            if (ctorInfo == null)
                throw new ArgumentNullException("ctorInfo");
            if (ctorInfo.GetParameters().Length > 0)
                throw new ArgumentException("ctorInfo has parameters", "ctorInfo");
            var m = new DynamicMethod("Create_" + typeof (T), typeof (T), Type.EmptyTypes, typeof (T));
            var emit = new EmitHelper(m.GetILGenerator());
            emit
                .newobj(ctorInfo)
                .ret();
            return (Func<T>)m.CreateDelegate(typeof (Func<T>));
        }

        #endregion

        #region Fields

        #region Getters

        public static Func<T, TResult> GetFieldGetter<T, TResult>(string fieldName)
        {
            var param = Expression.Parameter(typeof (T), "");
            var member = Expression.Field(param, fieldName);
            var lambda = Expression.Lambda(typeof (Func<T, TResult>), member, param);
            var compiled = (Func<T, TResult>)lambda.Compile();
            return compiled;
        }

        public static Func<T, TResult> GetFieldGetter<T, TResult>(FieldInfo fieldInfo)
        {
            Debug.Assert(fieldInfo.DeclaringType != null);
            var m = new DynamicMethod("Get_" + fieldInfo.Name, typeof (TResult), new[] {typeof (T)}, fieldInfo.DeclaringType);
            var emit = new EmitHelper(m.GetILGenerator());
            emit
                .ldarg_0
                .ldfld(fieldInfo)
                .ret();
            return (Func<T, TResult>)m.CreateDelegate(typeof (Func<T, TResult>));
        }

        public static Func<object, object> GetFieldGetter(Type declaringType, string fieldName)
        {
            var param = Expression.Parameter(typeof (object), "_");
            var member = Expression.Field(Expression.Convert(param, declaringType), fieldName);
            var lambda = Expression.Lambda(typeof (Func<object, object>), Expression.Convert(member, typeof (object)), param);
            var compiled = (Func<object, object>)lambda.Compile();
            return compiled;
        }

        #endregion

        #region Setters

        public static Action<T, TValue> GetFieldSetter<T, TValue>(string fieldName)
        {
            var param = Expression.Parameter(typeof (T), "");
            var field = (FieldInfo)Expression.Field(param, fieldName).Member;
            var m = new DynamicMethod("Set_" + fieldName, typeof (void), new[] {typeof (T), typeof (TValue)}, typeof (T));
            var emit = new EmitHelper(m.GetILGenerator());
            emit
                .ldarg_0
                .ldarg_1
                .stfld(field)
                .ret();
            return (Action<T, TValue>)m.CreateDelegate(typeof (Action<T, TValue>));
        }

        public static Action<T, TValue> GetFieldSetter<T, TValue>(FieldInfo fieldInfo)
        {
            Debug.Assert(fieldInfo.DeclaringType != null);
            var m = new DynamicMethod("Set_" + fieldInfo.Name, typeof (void), new[] {typeof (T), typeof (TValue)}, fieldInfo.DeclaringType);
            var emit = new EmitHelper(m.GetILGenerator());
            emit
                .ldarg_0
                .ldarg_1
                .stfld(fieldInfo)
                .ret();
            return (Action<T, TValue>)m.CreateDelegate(typeof (Action<T, TValue>));
        }

        public static Action<object, object> GetFieldSetter(Type declaringType, Type fieldType, string fieldName)
        {
            var param = Expression.Parameter(typeof (object), "");
            var field = (FieldInfo)Expression.Field(Expression.Convert(param, declaringType), fieldName).Member;
            var m = new DynamicMethod("Set_" + fieldName, typeof (void), new[] {typeof (object), typeof (object)}, declaringType);
            var emit = new EmitHelper(m.GetILGenerator());
            emit
                .ldarg_0
                .castType(declaringType)
                .ldarg_1
                .castType(fieldType)
                .stfld(field)
                .ret();
            return (Action<object, object>)m.CreateDelegate(typeof (Action<object, object>));
        }

        #endregion

        #endregion

        #region Static Fields

        public static Func<TResult> GetStaticFieldGetter<TResult>(Type declaringType, string fieldName)
        {
            var field = declaringType.GetField(fieldName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var member = Expression.Field(null, field);
            var lambda = Expression.Lambda(typeof (Func<TResult>), member);
            var compiled = (Func<TResult>)lambda.Compile();
            return compiled;
        }

        public static Action<TValue> GetStaticFieldSetter<TValue>(Type declaringType, string fieldName)
        {
            var field = declaringType.GetField(fieldName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var m = new DynamicMethod("Set_" + fieldName, typeof (void), new[] {typeof (TValue)}, declaringType);
            var emit = new EmitHelper(m.GetILGenerator());
            emit
                .nop
                .ldarg_0
                .stsfld(field)
                .ret();
            return (Action<TValue>)m.CreateDelegate(typeof (Action<TValue>));
        }

        #endregion

        #region Properties

        public static Func<object, object> GetPropertyGetter(Type declaringType, string fieldName)
        {
            var param = Expression.Parameter(typeof (object), "_");
            var member = Expression.Property(Expression.Convert(param, declaringType), fieldName);
            var lambda = Expression.Lambda(typeof (Func<object, object>), Expression.Convert(member, typeof (object)), param);
            var compiled = (Func<object, object>)lambda.Compile();
            return compiled;
        }

        #endregion

        #region Static Properties

        public static Func<TResult> GetStaticPropertyGetter<TResult>(Type declaringType, string fieldName)
        {
            var property = declaringType.GetProperty(fieldName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            var member = Expression.Property(null, property);
            var lambda = Expression.Lambda(typeof (Func<TResult>), member);
            var compiled = (Func<TResult>)lambda.Compile();
            return compiled;
        }

        #endregion

        #region Property Names

        public static string GetPropertyName(Expression<Func<object>> expr)
        {
            var convertExpression = expr.Body as UnaryExpression;
            if (convertExpression != null && convertExpression.NodeType != ExpressionType.Convert)
                throw new InvalidOperationException("Invalid expression");
            var memberExpression = (MemberExpression)(convertExpression != null ? convertExpression.Operand : expr.Body);
            return memberExpression.Member.Name;
        }

        /// <summary>
        /// Возвращает имя свойства из переданного лямбда-выражения вида "someObject => someObject.someProperty".
        /// </summary>
        /// <remarks>
        /// В некоторых случаях вызов свойства заворачивается в вызов Convert
        /// (https://devio.wordpress.com/2010/07/27/get-property-name-as-string-value/
        /// https://long2know.com/2015/07/eliminating-string-literals-in-net/),
        /// учитываем эти случаи.
        /// </remarks>
        public static string GetPropertyName<T, TResult>(Expression<Func<T, TResult>> expr)
        {
            var body = expr.Body as MemberExpression ?? (MemberExpression)((UnaryExpression)expr.Body).Operand;
            return body.Member.Name;
        }

        private static string GetPropertyName<U>(Expression<Func<U>> expr)
        {
            return ((MemberExpression)expr.Body).Member.Name;
        }

        public static string GetCommandName(Expression<Func<RoutedCommand>> expr)
        {
            return RemoveSuffix(GetPropertyName(expr), CommandSuffix);
        }

        public static string GetEventName(Expression<Func<RoutedEvent>> expr)
        {
            return RemoveSuffix(GetPropertyName(expr), EventSuffix);
        }

        public static void GetObjectAndPropertyName<TObj, TProp>(Expression<Func<TProp>> lambda, out TObj obj, out string propName)
            where TObj : class
        {
            propName = ((MemberExpression)lambda.Body).Member.Name;
            var param = ((ConstantExpression)((MemberExpression)((MemberExpression)lambda.Body).Expression).Expression).Value;
            var paramProp = param.GetType().GetFields().Single();
            obj = (TObj)paramProp.GetValue(param);
        }

        #endregion

        #region MemberInfo

        public static MemberInfo GetMemberInfo<T, U>(Expression<Func<T, U>> expr)
        {
            return ((MemberExpression)expr.Body).Member;
        }

        #endregion

        #region CloneAndReplaceParam

        public static Expression CloneAndReplaceParam(this LambdaExpression expr, Expression paramWith)
        {
            return expr.Body.CloneAndReplaceParam(expr.Parameters.Single(), paramWith);
        }

        // ReSharper disable RedundantCast
        public static Expression CloneAndReplaceParam(this Expression expr,
            ParameterExpression paramWhat, Expression paramWith)
        {
            if (expr == null)
                return null;
            // Добавить типы выражений, если возникнет потребность
            switch (expr.NodeType)
            {
                case ExpressionType.Constant:
                    return Expression.Constant(
                        ((ConstantExpression)expr).Value
                        );
                case ExpressionType.MemberAccess:
                    return
                        ((MemberExpression)expr).Member is PropertyInfo
                            ? Expression.Property(
                                ((MemberExpression)expr).Expression.CloneAndReplaceParam(paramWhat, paramWith),
                                ((MemberExpression)expr).Member as PropertyInfo
                                )
                            : ((MemberExpression)expr).Member is FieldInfo
                                ? Expression.Field(
                                    ((MemberExpression)expr).Expression.CloneAndReplaceParam(paramWhat, paramWith),
                                    ((MemberExpression)expr).Member as FieldInfo
                                    )
                                : null;
                case ExpressionType.Parameter:
                    return expr == paramWhat ? paramWith : expr;
                case ExpressionType.Not:
                    return Expression.Not(
                        ((UnaryExpression)expr).Operand.CloneAndReplaceParam(paramWhat, paramWith)
                        );
                case ExpressionType.Conditional:
                    return Expression.Condition(
                        ((ConditionalExpression)expr).Test.CloneAndReplaceParam(paramWhat, paramWith),
                        ((ConditionalExpression)expr).IfTrue.CloneAndReplaceParam(paramWhat, paramWith),
                        ((ConditionalExpression)expr).IfFalse.CloneAndReplaceParam(paramWhat, paramWith)
                        );
                case ExpressionType.Equal:
                    return Expression.Equal(
                        ((BinaryExpression)expr).Left.CloneAndReplaceParam(paramWhat, paramWith),
                        ((BinaryExpression)expr).Right.CloneAndReplaceParam(paramWhat, paramWith),
                        ((BinaryExpression)expr).IsLiftedToNull,
                        ((BinaryExpression)expr).Method
                        );
                case ExpressionType.NotEqual:
                    return Expression.NotEqual(
                        ((BinaryExpression)expr).Left.CloneAndReplaceParam(paramWhat, paramWith),
                        ((BinaryExpression)expr).Right.CloneAndReplaceParam(paramWhat, paramWith),
                        ((BinaryExpression)expr).IsLiftedToNull,
                        ((BinaryExpression)expr).Method
                        );
                case ExpressionType.Convert:
                    return Expression.ConvertChecked(
                        ((UnaryExpression)expr).Operand.CloneAndReplaceParam(paramWhat, paramWith),
                        ((UnaryExpression)expr).Type,
                        ((UnaryExpression)expr).Method
                        );
                case ExpressionType.Call:
                    return Expression.Call(
                        ((MethodCallExpression)expr).Object != null
                            ? ((MethodCallExpression)expr).Object.CloneAndReplaceParam(paramWhat, paramWith)
                            : null,
                        ((MethodCallExpression)expr).Method,
                        ((MethodCallExpression)expr).Arguments.Select(e => e.CloneAndReplaceParam(paramWhat, paramWith))
                        );
                case ExpressionType.Lambda:
                    return Expression.Lambda(
                        ((LambdaExpression)expr).Body.CloneAndReplaceParam(paramWhat, paramWith),
                        ((LambdaExpression)expr).Parameters.Select(e => (ParameterExpression)e.CloneAndReplaceParam(paramWhat, paramWith)).ToArray()
                        );
                case ExpressionType.Coalesce:
                    return Expression.Coalesce(
                        ((BinaryExpression)expr).Left.CloneAndReplaceParam(paramWhat, paramWith),
                        ((BinaryExpression)expr).Right.CloneAndReplaceParam(paramWhat, paramWith)
                        );
                default:
                    throw new NotSupportedException(
                        string.Format("Expression type {0} is not supported. Add support if necessary.", expr.NodeType));
            }
        }

        // ReSharper restore RedundantCast

        #endregion

        #region Private Functions

        private static string RemoveSuffix(string s, string suffix)
        {
            return s.EndsWith(suffix) ? s.Substring(0, s.Length - suffix.Length) : s;
        }

        #endregion
    }
}