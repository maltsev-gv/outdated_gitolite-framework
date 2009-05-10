using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.Language;
using Moq.Language.Flow;

namespace Resto.Framework.Testing
{
    public static partial class Moq
    {
        private const string INVALID_ORDER_FORMAT = "Wrong method call order. Expected place in order: {0}. Actual: {1}";
        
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
            Assert.IsTrue(placesInOrder.Contains(order.Current), INVALID_ORDER_FORMAT,
                          placesInOrder.Select(i => i.ToString()).Aggregate((result, next) => result + ", " + next),
                          order.Current);
        }

        public static IEnumerable<T> GetObjects<T>(this IEnumerable<IMock<T>> list) where T : class
        {
            return list.Select(o => o.Object);
        }

        public static IEnumerable<IMock<T>> CreateEnumerable<T>(int count) where T : class 
        {
            for (var i = 0; i < count; i++)
            {
                yield return TestBase.Mockery.Create<T>();
            }
        }
    }
}