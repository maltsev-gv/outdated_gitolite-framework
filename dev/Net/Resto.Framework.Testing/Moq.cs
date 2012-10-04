using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using JetBrains.Annotations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.Stub;
using Moq.Language.Flow;

namespace Resto.Framework.Testing
{
    public static partial class Moq
    {
        private const string InvalidOrderFormat = "Wrong method call order. Expected place in order: {0}. Actual: {1}";
        private static readonly MethodInfo CreateMethodInfo = typeof(MockFactory).GetMethod("Create", new Type[0]);

        public static Mock Create(this MockFactory mockery, Type type)
        {
            return (Mock)CreateMethodInfo.MakeGenericMethod(type).Invoke(mockery, new object[0]);
        }

        public static IExpect MoqExpect<T>(this T obj, [InstantHandle] Expression<Action<T>> action) where T : class
        {
            return Mock.Get(obj).Expect(action);
        }

        public static IExpect<TResult> MoqExpect<T, TResult>(this T obj, Expression<Func<T, TResult>> func) where T : class
        {
            return Mock.Get(obj).Expect(func);
        }

        public static IExpectGetter<TProperty> MoqExpectGet<T, TProperty>(this T obj, Expression<Func<T, TProperty>> func) where T : class
        {
            return Mock.Get(obj).ExpectGet(func);
        }

        public static IExpectSetter<TProperty> MoqExpectSet<T, TProperty>(this T obj, Expression<Func<T, TProperty>> func, TProperty value) where T : class
        {
            return Mock.Get(obj).ExpectSet(func, value);
        }

        public static IExpectSetter<TProperty> MoqExpectSet<T, TProperty>(this T obj, Expression<Func<T, TProperty>> func) where T : class
        {
            return Mock.Get(obj).ExpectSet(func);
        }

        public static void MoqStub<T, TProperty>(this T obj, Expression<Func<T, TProperty>> func) where T : class
        {
            ((Mock<T>)Mock.Get(obj)).Stub(func);
        }

        public static void MoqStub<T, TProperty>(this T obj, Expression<Func<T, TProperty>> func, TProperty initialValue) where T : class
        {
            ((Mock<T>)Mock.Get(obj)).Stub(func, initialValue);
        }

        [NotNull]
        public static MockedEvent<TEventArgs> MoqCreateEventHandler<T, TEventArgs>([NotNull] this T obj)
            where T : class
            where TEventArgs : EventArgs
        {
            return ((Mock<T>)Mock.Get(obj)).CreateEventHandler<TEventArgs>();
        }

        [NotNull]
        public static MockedEvent<EventArgs> MoqCreateEventHandler<T>([NotNull] this T obj) where T : class
        {
            return ((Mock<T>)Mock.Get(obj)).CreateEventHandler();
        }

        public static void MoqVerifyAll<T>(this T obj) where T : class
        {
            Mock.Get(obj).VerifyAll();
        }

        public static void MoqVerify<T>(this T obj) where T : class
        {
            Mock.Get(obj).Verify();
        }

        public static IExpect InOrder(this IExpect expect, CallOrder order, params int[] placesInOrder)
        {
            return new OrderedExpect(expect, order, placesInOrder);
        }

        public static IExpect<T> InOrder<T>(this IExpect<T> expect, CallOrder order, params int[] placesInOrder)
        {
            return new OrderedExpect<T>(expect, order, placesInOrder);
        }

        public static IExpectSetter<TProperty> InOrder<TProperty>(this IExpectSetter<TProperty> expect, CallOrder order, params int[] placesInOrder)
        {
            return new OrderedExpectSetter<TProperty>(expect, order, placesInOrder);
        }

        private static void VerifyOrder(CallOrder order, IEnumerable<int> placesInOrder)
        {
            order.Increment();
            Assert.IsTrue(placesInOrder.Contains(order.Current), InvalidOrderFormat,
                          placesInOrder.Select(i => i.ToString()).Aggregate((result, next) => result + ", " + next),
                          order.Current);
        }

        public static IEnumerable<T> GetObjects<T>(this IEnumerable<IMock<T>> list) where T : class
        {
            return list.Select(o => o.Object);
        }

        public static IEnumerable<IMock<T>> CreateEnumerable<T>(this MockFactory mockery, int count) where T : class
        {
            for (var i = 0; i < count; i++)
            {
                yield return mockery.Create<T>();
            }
        }
    }
}