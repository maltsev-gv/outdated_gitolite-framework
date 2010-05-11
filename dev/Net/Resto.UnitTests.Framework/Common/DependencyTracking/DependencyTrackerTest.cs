using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Resto.UnitTests.Framework.Common.DependencyTracking
{
    [TestClass]
    public sealed partial class DependencyTrackerTest
    {
        [TestMethod]
        public void BaseTest()
        {
            var model = new TestModel {Begin = 1, Duration = 5};
            model.Tracker.Register(model);

            Assert.AreEqual(6, model.End);

            model.Begin = 3;
            Assert.AreEqual(8, model.End);

            model.Duration = 10;
            Assert.AreEqual(13, model.End);


            model.Tracker.UnRegister(model);

            model.Begin = 1;
            Assert.AreEqual(13, model.End);

            model.Duration = 5;
            Assert.AreEqual(13, model.End);


            model.Tracker.Register(model);
            Assert.AreEqual(6, model.End);

            model.Begin = 3;
            Assert.AreEqual(8, model.End);

            model.Duration = 10;
            Assert.AreEqual(13, model.End);

            model.Tracker.UnRegister(model);
        }

        [TestMethod]
        public void WithoutTrackingOfTest1()
        {
            var model = new TestModel();

            model.Tracker.Register(model);
            Assert.IsTrue(model.Tracker.IsRegistered(model));
            Assert.IsTrue(model.Tracker.IsTracking(model));
            Assert.AreEqual(0, model.End);

            using (model.Tracker.WithoutTrackingOf(model))
            {
                Assert.IsTrue(model.Tracker.IsRegistered(model));
                Assert.IsFalse(model.Tracker.IsTracking(model));
                model.Begin = 1;
                model.Duration = 5;
                Assert.AreEqual(0, model.End);
            }

            Assert.IsTrue(model.Tracker.IsRegistered(model));
            Assert.IsTrue(model.Tracker.IsTracking(model));
            Assert.AreEqual(6, model.End);

            model.Tracker.UnRegister(model);
        }

        [TestMethod]
        public void WithoutTrackingOfTest2()
        {
            var model = new TestModel();

            model.Tracker.Register(model);
            Assert.IsTrue(model.Tracker.IsRegistered(model));
            Assert.IsTrue(model.Tracker.IsTracking(model));
            Assert.AreEqual(0, model.End);

            using (model.Tracker.WithoutTrackingOf(model))
            {
                Assert.IsTrue(model.Tracker.IsRegistered(model));
                Assert.IsFalse(model.Tracker.IsTracking(model));
                model.Begin = 1;
                model.Duration = 5;
                Assert.AreEqual(0, model.End);

                using (model.Tracker.WithoutTrackingOf(model))
                {
                    Assert.IsTrue(model.Tracker.IsRegistered(model));
                    Assert.IsFalse(model.Tracker.IsTracking(model));
                    Assert.AreEqual(0, model.End); 
                }

                Assert.IsTrue(model.Tracker.IsRegistered(model));
                Assert.IsFalse(model.Tracker.IsTracking(model));
                Assert.AreEqual(0, model.End);
            }

            Assert.IsTrue(model.Tracker.IsRegistered(model));
            Assert.IsTrue(model.Tracker.IsTracking(model));
            Assert.AreEqual(6, model.End);

            model.Tracker.UnRegister(model);
        }

        [TestMethod]
        public void WithoutTrackingOfTest3()
        {
            var model = new TestModel();

            model.Tracker.Register(model);
            Assert.IsTrue(model.Tracker.IsRegistered(model));
            Assert.IsTrue(model.Tracker.IsTracking(model));
            Assert.AreEqual(0, model.End);

            using (model.Tracker.WithoutTrackingOf(model))
            {
                Assert.IsTrue(model.Tracker.IsRegistered(model));
                Assert.IsFalse(model.Tracker.IsTracking(model));

                Assert.IsTrue(model.Tracker.IsRegistered(model));
                Assert.IsFalse(model.Tracker.IsTracking(model));

                model.Begin = 1;
                model.Duration = 5;
                Assert.AreEqual(0, model.End);
            }

            Assert.IsTrue(model.Tracker.IsRegistered(model));
            Assert.IsTrue(model.Tracker.IsTracking(model));
            Assert.AreEqual(6, model.End);

            model.Tracker.UnRegister(model);
        }

        [TestMethod]
        public void IsRegisteredAndIsTrackingTest()
        {
            var model = new TestModel();
            Assert.IsFalse(model.Tracker.IsRegistered(model));
            Assert.IsFalse(model.Tracker.IsTracking(model));

            model.Tracker.Register(model);
            Assert.IsTrue(model.Tracker.IsRegistered(model));
            Assert.IsTrue(model.Tracker.IsTracking(model));

            model.Tracker.UnRegister(model);
            Assert.IsFalse(model.Tracker.IsRegistered(model));
            Assert.IsFalse(model.Tracker.IsTracking(model));
        }

        [TestMethod]
        public void TwoModelsTest()
        {
            var model1 = new TestModelWithStaticTracker { Begin = 1, Duration = 2 };
            var model2 = new TestModelWithStaticTracker { Begin = 3, Duration = 7 };
            TestModelWithStaticTracker.Tracker.Register(model1);
            TestModelWithStaticTracker.Tracker.Register(model2);

            Assert.AreEqual(3, model1.End);
            Assert.AreEqual(10, model2.End);

            model1.Begin = 6;
            model2.Duration = 9;

            Assert.AreEqual(8, model1.End);
            Assert.AreEqual(12, model2.End);

            TestModelWithStaticTracker.Tracker.UnRegister(model1);
            TestModelWithStaticTracker.Tracker.UnRegister(model2);
        }

        [TestMethod]
        public void InheritanceWithSameTracker()
        {
            var model = new DerivedModelSameTracker { Begin = 1 };
            model.Tracker.Register(model);

            Assert.AreEqual(1, model.Begin);
            Assert.AreEqual(1.ToString(), model.BeginString);

            model.Begin = 3;
            Assert.AreEqual(3, model.Begin);
            Assert.AreEqual(3.ToString(), model.BeginString);

            model.Tracker.UnRegister(model);
        }

        [TestMethod]
        public void InheritanceWithOtherTracker()
        {
            var model = new DerivedModelOtherTracker { Begin = 1 };
            model.MyTracker.Register(model);
            model.Tracker.Register(model);

            Assert.AreEqual(1, model.Begin);
            Assert.AreEqual(1.ToString(), model.BeginString);

            model.Begin = 3;
            Assert.AreEqual(3, model.End);
            Assert.AreEqual(3.ToString(), model.BeginString);

            model.MyTracker.UnRegister(model);
            model.Tracker.UnRegister(model);
        }

        [TestMethod]
        public void CascadeDependenciesTest()
        {
            var model = new CascadeDependenciesModel {First = 1};
            model.AddDependenciesDirectOrder();
            model.Tracker.Register(model);

            Assert.AreEqual(2, model.Second);
            Assert.AreEqual(3, model.Third);

            model.First = 10;

            Assert.AreEqual(11, model.Second);
            Assert.AreEqual(12, model.Third);

            model.Tracker.UnRegister(model);


            model = new CascadeDependenciesModel {First = 1};
            model.AddDependenciesReverseOrder();
            model.Tracker.Register(model);

            Assert.AreEqual(2, model.Second);
            Assert.AreEqual(3, model.Third);

            model.First = 10;

            Assert.AreEqual(11, model.Second);
            Assert.AreEqual(12, model.Third);

            model.Tracker.UnRegister(model);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void PropertyTypeMismatchTest()
        {
            new TypeMismatchModel();
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void PropertyImplicitTypeConversionTest()
        {
            new ImplicitTypeConversionModel();
        }

        [TestMethod]
        public void NotifyCollectionChangedTest()
        {
            var model = new NotifyCollectionChangedModel();

            model.Tracker.Register(model);
            Assert.AreEqual(0, model.Count);

            model.Collection.Add(1);
            Assert.AreEqual(1, model.Count);

            model.Collection.Add(1);
            model.Collection.Add(1);
            Assert.AreEqual(3, model.Count);

            model.Collection.Clear();
            Assert.AreEqual(0, model.Count);

            model.Tracker.UnRegister(model);

            model.Collection.Add(1);
            model.Collection.Add(1);
            Assert.AreEqual(0, model.Count);
        }

        [TestMethod]
        public void NotifyCollectionElementChangedTest()
        {
            var model = new CollectionOwnerModel();

            model.Tracker.Register(model);
            Assert.AreEqual(0, model.Sum);

            model.Collection.Add(new CollectionItemModel{Value = 1}); // { 1 }
            Assert.AreEqual(1, model.Sum);

            model.Collection.Add(new CollectionItemModel { Value = 5 }); // { 1, 5 }
            Assert.AreEqual(6, model.Sum);

            model.Collection[0].Value = 9; // { 9, 5 }
            Assert.AreEqual(14, model.Sum);


            model.Tracker.UnRegister(model);

            model.Collection.Add(new CollectionItemModel { Value = 3 }); // { 9, 5, 3 }
            Assert.AreEqual(14, model.Sum);

            model.Collection[1].Value = 1; // { 9, 1, 3}
            Assert.AreEqual(14, model.Sum);


            model.Tracker.Register(model);   // { 9, 1, 3}
            Assert.AreEqual(13, model.Sum);

            model.Collection.RemoveAt(0); // { 1, 3 }
            Assert.AreEqual(4, model.Sum);

            model.Collection[0].Value = 5; // { 5, 3 }
            Assert.AreEqual(8, model.Sum);

            model.Collection[1].Value = 4; // { 5, 4 }
            Assert.AreEqual(9, model.Sum);


            model.Tracker.UnRegister(model);

            model.Collection.Add(new CollectionItemModel { Value = 100 }); // { 5, 4, 100 }
            Assert.AreEqual(9, model.Sum);

            model.Collection[0].Value = 9; // { 9, 4, 100 }
            Assert.AreEqual(9, model.Sum);

            model.Collection[1].Value = 4; // { 9, 8, 100 }
            Assert.AreEqual(9, model.Sum);

            model.Collection[2].Value = 7; // { 9, 8, 7 }
            Assert.AreEqual(9, model.Sum);
        }

        [TestMethod]
        public void ChildObjectPropertyChangedTest()
        {
            var model = new ModelWithChild();

            model.Tracker.Register(model);
            Assert.AreEqual(0, model.Sum);

            model.Child.Value = 2;
            Assert.AreEqual(4, model.Sum);

            model.Tracker.UnRegister(model);

            model.Child.Value = 1;
            Assert.AreEqual(4, model.Sum);
        }

//        [TestMethod]
//        public void DefaultDependentPropertyValueTest()
//        {
//            EvaluatorFaultBehaviourModel.RaiseException = false;
//            var obj = new EvaluatorFaultBehaviourModel();
//
//            EvaluatorFaultBehaviourModel.Value = 4;
//            obj.Prop2Source++;
//            Assert.AreEqual(4, obj.Prop2);
//
//            EvaluatorFaultBehaviourModel.Value = 5;
//            EvaluatorFaultBehaviourModel.RaiseException = true;
//            obj.Prop2Source++;
//            Assert.AreEqual(17, obj.Prop2);
//        }
//
//        [TestMethod]
//        public void HideEvaluationExceptionTest()
//        {
//            EvaluatorFaultBehaviourModel.RaiseException = false;
//            var obj = new EvaluatorFaultBehaviourModel();
//
//            EvaluatorFaultBehaviourModel.Value = 4;
//            obj.Prop1Source++;
//            Assert.AreEqual(4, obj.Prop1);
//
//            EvaluatorFaultBehaviourModel.Value = 5;
//            EvaluatorFaultBehaviourModel.RaiseException = true;
//            obj.Prop1Source++;
//            Assert.AreEqual(4, obj.Prop1);
//
//            EvaluatorFaultBehaviourModel.RaiseException = false;
//            obj.Prop1Source++;
//            Assert.AreEqual(5, obj.Prop1);
//        }
    }
}