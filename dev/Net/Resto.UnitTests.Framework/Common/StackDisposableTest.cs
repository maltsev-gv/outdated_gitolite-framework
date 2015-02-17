using System;
using System.Collections.Generic;
using System.Reactive.Disposables;

using NUnit.Framework;

using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class StackDisposableTest
    {
        private sealed class ActionDisposable : IDisposable
        {
            private readonly Action onDispose;

            public ActionDisposable(Action onDispose)
            {
                this.onDispose = onDispose;
            }

            public void Dispose()
            {
                // Для тестов важно что делегат вызывается при каждом вызове Dispose, а не только при первом.
                onDispose();
            }
        }

        [Test]
        public void IsDisposedProperty()
        {
            var d = new StackDisposable();

            Assert.IsFalse(d.IsDisposed);

            
            d.Dispose();

            Assert.IsTrue(d.IsDisposed);
        }

        [Test]
        public void Dispose()
        {
            var disposeResults = new List<int>();

            var d = new StackDisposable();

            d.Push(new ActionDisposable(() => disposeResults.Add(1)));
            d.Push(new ActionDisposable(() => disposeResults.Add(2)));
            d.Push(new ActionDisposable(() => disposeResults.Add(3)));

            d.Dispose();

            CollectionAssert.AreEqual(new [] { 3, 2, 1}, disposeResults);
            

            disposeResults.Clear();

            d.Dispose();

            CollectionAssert.IsEmpty(disposeResults);
        }

        [Test]
        public void PushNull()
        {
            var d = new StackDisposable();

            Assert.That(() => d.Push(null), Throws.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public void PushToDisposed()
        {
            var d = new StackDisposable();
            d.Dispose();

            Assert.That(() => d.Push(Disposable.Empty), Throws.InstanceOf<ObjectDisposedException>());
        }

        [Test]
        public void RecursiveDisposing()
        {
            var disposeResults = new List<int>();

            var d = new StackDisposable();

            d.Push(new ActionDisposable(() => disposeResults.Add(1)));
            d.Push(d);
            d.Push(new ActionDisposable(() => disposeResults.Add(2)));
            d.Push(new ActionDisposable(() => d.Dispose()));
            d.Push(new ActionDisposable(() => disposeResults.Add(3)));

            d.Dispose();

            CollectionAssert.AreEqual(new[] { 3, 2, 1 }, disposeResults);


            disposeResults.Clear();

            d.Dispose();

            CollectionAssert.IsEmpty(disposeResults);
        }
    }
}