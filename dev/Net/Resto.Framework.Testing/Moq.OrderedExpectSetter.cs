using System;
using Moq;
using Moq.Language;
using Moq.Language.Flow;

namespace Resto.Framework.Testing
{
    partial class Moq
    {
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

            public IVerifies AtMost(int callCount)
            {
                return BaseExpect.Callback(VerifyOrder).AtMost(callCount);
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

            public void Never()
            {
                BaseExpect.Never();
            }
        }
    }
}
