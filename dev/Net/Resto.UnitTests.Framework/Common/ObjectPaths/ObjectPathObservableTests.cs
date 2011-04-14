using System;
using NUnit.Framework;
using Resto.Framework.Common.ObjectPaths;

namespace Resto.UnitTests.Framework.Common.ObjectPaths
{
    [TestFixture]
    public sealed class ObjectPathObservableTests
    {
        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void ObjectPathObservable_CtorTest()
        {
            new ObjectPathObservable<PropertyTestModel<int>>(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void ObjectPathObservable_StartTrackingChangesTest()
        {
            var x = new ObjectPathObservable<PropertyTestModel<int>>(PropertyTestModel<int>.DependencyProperty1);
            x.StartTrackingChanges(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentNullException))]
        public void ObjectPathObservable_StopTrackingChangesTest()
        {
            var x = new ObjectPathObservable<PropertyTestModel<int>>(PropertyTestModel<int>.DependencyProperty1);
            x.StopTrackingChanges(null);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void ObjectPathObservable_GenericParameterTypeTest1()
        {
            var x = new ObjectPathObservable<string>(PropertyTestModel<int>.DependencyProperty1);
            x.StartTrackingChanges(string.Empty);
        }

        [Test]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void ObjectPathObservable_GenericParameterTypeTest2()
        {
            var x = new ObjectPathObservable<string>(PropertyTestModel<int>.DependencyProperty1);
            x.StopTrackingChanges(string.Empty);
        }

        [Test]
        public void ObjectPathObservableTest()
        {
            var obj1 = new PropertyTestModel<int>();
            var obj2 = new PropertyTestModel<int>();

            var observable = new ObjectPathObservable<PropertyTestModel<int>>(PropertyTestModel<int>.DependencyProperty1);

            var obj1Counter = 0;
            var obj2Counter = 0;

            observable.StartTrackingChanges(obj1);
            observable.Subscribe(model =>
            {
                if (model == obj1)
                    obj1Counter++;
                else if (model == obj2)
                    obj2Counter++;
                else
                    Assert.Fail();
            });

            obj1.Property1++;
            Assert.AreEqual(1, obj1Counter);
            Assert.AreEqual(0, obj2Counter);

            obj2.Property1++;
            Assert.AreEqual(1, obj1Counter);
            Assert.AreEqual(0, obj2Counter);

            observable.StartTrackingChanges(obj2);
            obj1.Property1++;
            Assert.AreEqual(2, obj1Counter);
            Assert.AreEqual(0, obj2Counter);

            obj2.Property1++;
            Assert.AreEqual(2, obj1Counter);
            Assert.AreEqual(1, obj2Counter);

            observable.StopTrackingChanges(obj1);
            obj1.Property1++;
            Assert.AreEqual(2, obj1Counter);
            Assert.AreEqual(1, obj2Counter);

            obj2.Property1++;
            Assert.AreEqual(2, obj1Counter);
            Assert.AreEqual(2, obj2Counter);

            observable.StopTrackingChanges(obj2);
            obj1.Property1++;
            Assert.AreEqual(2, obj1Counter);
            Assert.AreEqual(2, obj2Counter);

            obj2.Property1++;
            Assert.AreEqual(2, obj1Counter);
            Assert.AreEqual(2, obj2Counter);
        }
    }
}
