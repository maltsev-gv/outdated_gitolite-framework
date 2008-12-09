using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.Language;
using Moq.Language.Flow;

namespace Resto.Framework.Testing
{
    public static class Moq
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

        public static List<T> MocksToObjects<T>(this IEnumerable<IMock<T>> list) where T : class
        {
            return list.Select(o => o.Object).ToList();
        }

        private class OrderedExpect : IExpect
        {
            private readonly IExpect BaseExpect;
            private readonly CallOrder Order;
            private readonly int[] PlacesInOrder;
            public OrderedExpect(IExpect expect, CallOrder order, params int[] placesInOrder)
            {
                BaseExpect = expect;
                Order = order;
                PlacesInOrder = placesInOrder;
                BaseExpect.Callback(VerifyOrder);
            }

            public ICallbackResult Callback(Action callback)
            {
                return BaseExpect.Callback(() =>
                                               {
                                                   VerifyOrder();
                                                   callback();
                                               });
            }

            public ICallbackResult Callback<T>(Action<T> callback)
            {
                return BaseExpect.Callback((T t1) =>
                                               {
                                                   VerifyOrder();
                                                   callback(t1);
                                               });
            }

            public ICallbackResult Callback<T1, T2>(Action<T1, T2> callback)
            {
                return BaseExpect.Callback((T1 t1, T2 t2) => {
                                                                 VerifyOrder();
                                                                 callback(t1, t2);
                });
            }

            public ICallbackResult Callback<T1, T2, T3>(Action<T1, T2, T3> callback)
            {
                return BaseExpect.Callback((T1 t1, T2 t2, T3 t3) => {
                                                                        VerifyOrder(); 
                                                                        callback(t1, t2, t3);
                });
            }

            public ICallbackResult Callback<T1, T2, T3, T4>(Action<T1, T2, T3, T4> callback)
            {
                return BaseExpect.Callback((T1 t1, T2 t2, T3 t3, T4 t4) => {
                                                                               VerifyOrder(); 
                                                                               callback(t1, t2, t3, t4); 
                });
            }

            public IThrowsResult Throws(Exception exception)
            {
                return BaseExpect.Callback(VerifyOrder).Throws(exception);
            }

            public IThrowsResult Throws<TException>() where TException : Exception, new()
            {
                return BaseExpect.Callback(VerifyOrder).Throws<TException>();
            }

            public IVerifies AtMostOnce()
            {
                return BaseExpect.Callback(VerifyOrder).AtMostOnce();
            }

            public void Verifiable()
            {
                BaseExpect.Verifiable();
            }

            public IVerifies Raises(MockedEvent eventHandler, EventArgs args)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, args);
            }

            public IVerifies Raises(MockedEvent eventHandler, Func<EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            public IVerifies Raises<T>(MockedEvent eventHandler, Func<T, EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            public IVerifies Raises<T1, T2>(MockedEvent eventHandler, Func<T1, T2, EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            public IVerifies Raises<T1, T2, T3>(MockedEvent eventHandler, Func<T1, T2, T3, EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            public IVerifies Raises<T1, T2, T3, T4>(MockedEvent eventHandler, Func<T1, T2, T3, T4, EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            private void VerifyOrder()
            {
                Moq.VerifyOrder(Order, PlacesInOrder);
            }
        }

        private class OrderedExpect<T> : IExpect<T>
        {
            private readonly IExpect<T> BaseExpect;
            private readonly CallOrder Order;
            private readonly int[] PlacesInOrder;
            public OrderedExpect(IExpect<T> expect, CallOrder order, params int[] placesInOrder)
            {
                BaseExpect = expect;
                Order = order;
                PlacesInOrder = placesInOrder;
                BaseExpect.Callback(VerifyOrder);
            }
            
            public IReturnsThrows<T> Callback(Action callback)
            {
                return BaseExpect.Callback(() =>
                                               {
                                                   VerifyOrder();
                                                   callback();
                                               });
            }

            public IReturnsThrows<T> Callback<T1>(Action<T1> callback)
            {
                return BaseExpect.Callback((T1 t1) =>
                                               {
                                                   VerifyOrder();
                                                   callback(t1);
                                               });
            }

            public IReturnsThrows<T> Callback<T1, T2>(Action<T1, T2> callback)
            {
                return BaseExpect.Callback((T1 t1, T2 t2) =>
                                               {
                                                   VerifyOrder();
                                                   callback(t1, t2);
                                               });
            }

            public IReturnsThrows<T> Callback<T1, T2, T3>(Action<T1, T2, T3> callback)
            {
                return BaseExpect.Callback((T1 t1, T2 t2, T3 t3) =>
                                               {
                                                   VerifyOrder();
                                                   callback(t1, t2, t3);
                                               });
            }

            public IReturnsThrows<T> Callback<T1, T2, T3, T4>(Action<T1, T2, T3, T4> callback)
            {
                return BaseExpect.Callback((T1 t1, T2 t2, T3 t3, T4 t4) => {
                                                                               VerifyOrder();
                                                                               callback(t1, t2, t3, t4);
                });
            }

            public IReturnsResult Returns(T value)
            {
                return BaseExpect.Callback(VerifyOrder).Returns(value);
            }

            public IReturnsResult Returns(Func<T> valueFunction)
            {
                return BaseExpect.Callback(VerifyOrder).Returns(valueFunction);
            }

            public IReturnsResult Returns<T1>(Func<T1, T> valueFunction)
            {
                return BaseExpect.Callback(VerifyOrder).Returns(valueFunction);
            }

            public IReturnsResult Returns<T1, T2>(Func<T1, T2, T> valueFunction)
            {
                return BaseExpect.Callback(VerifyOrder).Returns(valueFunction);
            }

            public IReturnsResult Returns<T1, T2, T3>(Func<T1, T2, T3, T> valueFunction)
            {
                return BaseExpect.Callback(VerifyOrder).Returns(valueFunction);
            }

            public IReturnsResult Returns<T1, T2, T3, T4>(Func<T1, T2, T3, T4, T> valueFunction)
            {
                return BaseExpect.Callback(VerifyOrder).Returns(valueFunction);
            }

            public IThrowsResult Throws(Exception exception)
            {
                return BaseExpect.Callback(VerifyOrder).Throws(exception);
            }

            public IThrowsResult Throws<TException>() where TException : Exception, new()
            {
                return BaseExpect.Callback(VerifyOrder).Throws<TException>();
            }

            private void VerifyOrder()
            {
                Moq.VerifyOrder(Order, PlacesInOrder);
            }
        }

        private class OrderedExpectSetter<TProperty> : IExpectSetter<TProperty>
        {
            private readonly IExpectSetter<TProperty> BaseExpect;
            private readonly CallOrder Order;
            private readonly int[] PlacesInOrder;
            public OrderedExpectSetter(IExpectSetter<TProperty> expect, CallOrder order, params int[] placesInOrder)
            {
                BaseExpect = expect;
                Order = order;
                PlacesInOrder = placesInOrder;
                BaseExpect.Callback(VerifyOrder);
            }
            
            public ICallbackResult Callback(Action<TProperty> callback)
            {
                return BaseExpect.Callback(t1 =>
                                               {
                                                   VerifyOrder(t1);
                                                   callback(t1);
                                               });
            }

            public IThrowsResult Throws(Exception exception)
            {
                return BaseExpect.Callback(VerifyOrder).Throws(exception);
            }

            public IThrowsResult Throws<TException>() where TException : Exception, new()
            {
                return BaseExpect.Callback(VerifyOrder).Throws<TException>();
            }

            public IVerifies AtMostOnce()
            {
                return BaseExpect.Callback(VerifyOrder).AtMostOnce();
            }

            public void Verifiable()
            {
                BaseExpect.Callback(VerifyOrder).Verifiable();
            }

            public IVerifies Raises(MockedEvent eventHandler, EventArgs args)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, args);
            }

            public IVerifies Raises(MockedEvent eventHandler, Func<EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            public IVerifies Raises<T>(MockedEvent eventHandler, Func<T, EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            public IVerifies Raises<T1, T2>(MockedEvent eventHandler, Func<T1, T2, EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            public IVerifies Raises<T1, T2, T3>(MockedEvent eventHandler, Func<T1, T2, T3, EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            public IVerifies Raises<T1, T2, T3, T4>(MockedEvent eventHandler, Func<T1, T2, T3, T4, EventArgs> func)
            {
                return BaseExpect.Callback(VerifyOrder).Raises(eventHandler, func);
            }

            private void VerifyOrder(TProperty prop)
            {
                Moq.VerifyOrder(Order, PlacesInOrder);
            }
        }
    }
}