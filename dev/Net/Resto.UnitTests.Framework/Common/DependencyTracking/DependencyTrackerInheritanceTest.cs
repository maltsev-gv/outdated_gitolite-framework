using System;
using System.Windows;
using NUnit.Framework;
using Resto.Framework.Common.DependencyTracking;
using Resto.Framework.Common.ObjectPaths;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common.DependencyTracking
{
    [TestFixture]
    public sealed class DependencyTrackerInheritanceTest : TestFixtureBase
    {
        private AnotherModel anotherModel;

        protected override void SetUp()
        {
            base.SetUp();
            anotherModel = new AnotherModel();
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void GetWrapperFor_Test1()
        {
            new DependenciesTracker<Parent>().GetWrapperFor<Parent>();
        }

        [Test]
        public void GetWrapperFor_Test2()
        {
            var tracker = new DependenciesTracker<Parent>();
            Assert.AreSame(tracker.GetWrapperFor<Child>(), tracker.GetWrapperFor<Child>());
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void UnregisterWithoutRegister_Test1()
        {
            Child.ChildWrapper.UnRegister(new Child());
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void UnregisterWithoutRegister_Test2()
        {
            var grandchild = new Grandchild();

            Parent.Tracker.Register(grandchild);
            Grandchild.GrandchildWrapper.Register(grandchild);
            Child.ChildWrapper.UnRegister(grandchild);
        }

        [Test]
        public void Register_Test1()
        {
            var child = new Child();              // 0

            Assert.IsFalse(Parent.Tracker.IsRegistered(child));
            Assert.IsFalse(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsTracking(child));
            Assert.IsFalse(Child.ChildWrapper.IsTracking(child));

            Parent.Tracker.Register(child);       // 1
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsFalse(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsTracking(child));
            Assert.IsFalse(Child.ChildWrapper.IsTracking(child));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(child));

            Child.ChildWrapper.Register(child);   // 2
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
            Assert.IsTrue(Parent.Tracker.IsTracking(child));
            Assert.IsTrue(Child.ChildWrapper.IsTracking(child));
            Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));

            Child.ChildWrapper.UnRegister(child); // 1
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsFalse(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsTracking(child));
            Assert.IsFalse(Child.ChildWrapper.IsTracking(child));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(child));

            Parent.Tracker.UnRegister(child);     // 0
            Child.ChildWrapper.Register(child);   // 1
            Assert.IsFalse(Parent.Tracker.IsRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsTracking(child));
            Assert.IsFalse(Child.ChildWrapper.IsTracking(child));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(child));

            Parent.Tracker.Register(child);       // 2
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
            Assert.IsTrue(Parent.Tracker.IsTracking(child));
            Assert.IsTrue(Child.ChildWrapper.IsTracking(child));
            Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));

            Parent.Tracker.UnRegister(child);
            Child.ChildWrapper.UnRegister(child);
        }

        [Test]
        public void Register_Test2()
        {
            var grandchild = new Grandchild();                   // 0

            Assert.IsFalse(Parent.Tracker.IsRegistered(grandchild));
            Assert.IsFalse(Child.ChildWrapper.IsRegistered(grandchild));
            Assert.IsFalse(Grandchild.GrandchildWrapper.IsRegistered(grandchild));
            Assert.IsFalse(Parent.Tracker.IsTracking(grandchild));
            Assert.IsFalse(Child.ChildWrapper.IsTracking(grandchild));
            Assert.IsFalse(Grandchild.GrandchildWrapper.IsTracking(grandchild));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(grandchild));

            Grandchild.GrandchildWrapper.Register(grandchild);   // 1
            Child.ChildWrapper.Register(grandchild);             // 2
            Assert.IsFalse(Parent.Tracker.IsRegistered(grandchild));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(grandchild));
            Assert.IsTrue(Grandchild.GrandchildWrapper.IsRegistered(grandchild));
            Assert.IsFalse(Parent.Tracker.IsTracking(grandchild));
            Assert.IsFalse(Child.ChildWrapper.IsTracking(grandchild));
            Assert.IsFalse(Grandchild.GrandchildWrapper.IsTracking(grandchild));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(grandchild));

            Parent.Tracker.Register(grandchild);                 // 3
            Assert.IsTrue(Parent.Tracker.IsRegistered(grandchild));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(grandchild));
            Assert.IsTrue(Grandchild.GrandchildWrapper.IsRegistered(grandchild));
            Assert.IsTrue(Parent.Tracker.IsTracking(grandchild));
            Assert.IsTrue(Child.ChildWrapper.IsTracking(grandchild));
            Assert.IsTrue(Grandchild.GrandchildWrapper.IsTracking(grandchild));
            Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(grandchild));

            Parent.Tracker.UnRegister(grandchild);               // 2
            Assert.IsFalse(Parent.Tracker.IsRegistered(grandchild));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(grandchild));
            Assert.IsTrue(Grandchild.GrandchildWrapper.IsRegistered(grandchild));
            Assert.IsFalse(Parent.Tracker.IsTracking(grandchild));
            Assert.IsFalse(Child.ChildWrapper.IsTracking(grandchild));
            Assert.IsFalse(Grandchild.GrandchildWrapper.IsTracking(grandchild));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(grandchild));

            Child.ChildWrapper.UnRegister(grandchild);           // 1
            Grandchild.GrandchildWrapper.UnRegister(grandchild); // 0
            Assert.IsFalse(Parent.Tracker.IsRegistered(grandchild));
            Assert.IsFalse(Child.ChildWrapper.IsRegistered(grandchild));
            Assert.IsFalse(Grandchild.GrandchildWrapper.IsRegistered(grandchild));
            Assert.IsFalse(Parent.Tracker.IsTracking(grandchild));
            Assert.IsFalse(Child.ChildWrapper.IsTracking(grandchild));
            Assert.IsFalse(Grandchild.GrandchildWrapper.IsTracking(grandchild));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(grandchild));
        }

        [Test]
        public void OverrideDependency_Test()
        {
            var parent = new Parent();
            var child = new Child();
            var child2 = new ChildOfChild();
            var grandchild = new Grandchild();
            var grandchild2 = new ChildOfGrandchild();

            Parent.Tracker.Register(parent);
            Parent.Tracker.Register(child);
            Parent.Tracker.Register(child2);
            Parent.Tracker.Register(grandchild);
            Parent.Tracker.Register(grandchild2);
            Child.ChildWrapper.Register(child);
            Child.ChildWrapper.Register(child2);
            Child.ChildWrapper.Register(grandchild);
            Child.ChildWrapper.Register(grandchild2);
            Grandchild.GrandchildWrapper.Register(grandchild);
            Grandchild.GrandchildWrapper.Register(grandchild2);

            Assert.AreEqual(0, parent.Target1);
            Assert.AreEqual(0, child.Target1);
            Assert.AreEqual(0, child2.Target1);
            Assert.AreEqual(0, child.Target2);
            Assert.AreEqual(0, child2.Target2);
            Assert.AreEqual(0, parent.Target1);
            Assert.AreEqual(0, grandchild.Target2);
            Assert.AreEqual(0, grandchild2.Target2);
            Assert.AreEqual(0, grandchild.Target3);
            Assert.AreEqual(0, grandchild2.Target3);


            parent.Source1 = 3;
            child.Source1 = 3;
            child2.Source1 = 3;
            child.Source2 = 4;
            child2.Source2 = 4;
            grandchild.Source1 = 3;
            grandchild2.Source1 = 3;
            grandchild.Source2 = 4;
            grandchild2.Source2 = 4;
            grandchild.Source3 = 5;
            grandchild2.Source3 = 5;

            Assert.AreEqual(3, parent.Target1);
            Assert.AreEqual(6, child.Target1);
            Assert.AreEqual(6, child2.Target1);
            Assert.AreEqual(4, child.Target2);
            Assert.AreEqual(4, child2.Target2);
            Assert.AreEqual(30, grandchild.Target1);
            Assert.AreEqual(30, grandchild2.Target1);
            Assert.AreEqual(20, grandchild.Target2);
            Assert.AreEqual(20, grandchild2.Target2);
            Assert.AreEqual(5, grandchild.Target3);
            Assert.AreEqual(5, grandchild2.Target3);


            Parent.Tracker.UnRegister(parent);
            Parent.Tracker.UnRegister(child);
            Parent.Tracker.UnRegister(child2);
            Parent.Tracker.UnRegister(grandchild);
            Parent.Tracker.UnRegister(grandchild2);
            Child.ChildWrapper.UnRegister(child);
            Child.ChildWrapper.UnRegister(child2);
            Child.ChildWrapper.UnRegister(grandchild);
            Child.ChildWrapper.UnRegister(grandchild2);
            Grandchild.GrandchildWrapper.UnRegister(grandchild);
            Grandchild.GrandchildWrapper.UnRegister(grandchild2);
        }

        [Test]
        public void WithoutTrackingOf_Test1()
        {
            var child = new Child();
            Parent.Tracker.Register(child);
            Child.ChildWrapper.Register(child);

            Assert.IsTrue(Parent.Tracker.IsTracking(child));
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsPaused(child));
            Assert.IsFalse(Child.ChildWrapper.IsPaused(child));
            Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsCompletelyRegistered(child));

            using (Parent.Tracker.WithoutTrackingOf(child))
            {
                Assert.IsFalse(Parent.Tracker.IsTracking(child));
                Assert.IsTrue(Parent.Tracker.IsRegistered(child));
                Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
                Assert.IsTrue(Parent.Tracker.IsPaused(child));
                Assert.IsTrue(Child.ChildWrapper.IsPaused(child));
                Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));
                Assert.IsTrue(Child.ChildWrapper.IsCompletelyRegistered(child));

                child.Source2 = 1;
                Assert.AreEqual(0, child.Target2);
            }

            Assert.IsTrue(Parent.Tracker.IsTracking(child));
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsPaused(child));
            Assert.IsFalse(Child.ChildWrapper.IsPaused(child));
            Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsCompletelyRegistered(child));

            Assert.AreEqual(1, child.Target2);

            Child.ChildWrapper.UnRegister(child);
            Parent.Tracker.UnRegister(child);
        }

        [Test]
        public void WithoutTrackingOf_Test2()
        {
            var child = new Child();
            Parent.Tracker.Register(child);
            Child.ChildWrapper.Register(child);

            Assert.IsTrue(Parent.Tracker.IsTracking(child));
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsPaused(child));
            Assert.IsFalse(Child.ChildWrapper.IsPaused(child));
            Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsCompletelyRegistered(child));

            using (Parent.Tracker.WithoutTrackingOf(child))
            {
                Assert.IsFalse(Parent.Tracker.IsTracking(child));
                Assert.IsTrue(Parent.Tracker.IsRegistered(child));
                Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
                Assert.IsTrue(Parent.Tracker.IsPaused(child));
                Assert.IsTrue(Child.ChildWrapper.IsPaused(child));
                Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));
                Assert.IsTrue(Child.ChildWrapper.IsCompletelyRegistered(child));

                child.Source2 = 1;
                Assert.AreEqual(0, child.Target2);

                using (Child.ChildWrapper.WithoutTrackingOf(child))
                {
                    Assert.IsFalse(Parent.Tracker.IsTracking(child));
                    Assert.IsTrue(Parent.Tracker.IsRegistered(child));
                    Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
                    Assert.IsTrue(Parent.Tracker.IsPaused(child));
                    Assert.IsTrue(Child.ChildWrapper.IsPaused(child));
                    Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));
                    Assert.IsTrue(Child.ChildWrapper.IsCompletelyRegistered(child));

                    Assert.AreEqual(0, child.Target2);
                }
            }

            Assert.IsTrue(Parent.Tracker.IsTracking(child));
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsPaused(child));
            Assert.IsFalse(Child.ChildWrapper.IsPaused(child));
            Assert.IsTrue(Parent.Tracker.IsCompletelyRegistered(child));
            Assert.IsTrue(Child.ChildWrapper.IsCompletelyRegistered(child));

            Assert.AreEqual(1, child.Target2);

            Child.ChildWrapper.UnRegister(child);
            Parent.Tracker.UnRegister(child);
        }

        [Test]
        public void WithoutTrackingOf_Test3()
        {
            var child = new Child();
            Parent.Tracker.Register(child);

            Assert.IsFalse(Parent.Tracker.IsTracking(child));
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsFalse(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsPaused(child));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(child));

            using (Parent.Tracker.WithoutTrackingOf(child))
            {
                Assert.IsFalse(Parent.Tracker.IsTracking(child));
                Assert.IsTrue(Parent.Tracker.IsRegistered(child));
                Assert.IsFalse(Child.ChildWrapper.IsRegistered(child));
                Assert.IsFalse(Parent.Tracker.IsPaused(child));
                Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(child));
            }

            Assert.IsFalse(Parent.Tracker.IsTracking(child));
            Assert.IsTrue(Parent.Tracker.IsRegistered(child));
            Assert.IsFalse(Child.ChildWrapper.IsRegistered(child));
            Assert.IsFalse(Parent.Tracker.IsPaused(child));
            Assert.IsFalse(Parent.Tracker.IsCompletelyRegistered(child));

            Parent.Tracker.UnRegister(child);
        }

        [Test]
        public void InheritanceTreeTest()
        {
            var child1 = new Child();
            var child2 = new Child2();

            Parent.Tracker.Register(child1);
            Parent.Tracker.Register(child2);
            Child.ChildWrapper.Register(child1);
            Child2.ChildWrapper.Register(child2);


            Assert.AreEqual(0, child1.Target1);
            Assert.AreEqual(0, child2.Target1);

            child1.Source1 = 2;
            child2.Source1 = 2;
            Assert.AreEqual(4, child1.Target1);
            Assert.AreEqual(10, child2.Target1);


            Parent.Tracker.UnRegister(child1);
            Parent.Tracker.UnRegister(child2);
            Child.ChildWrapper.UnRegister(child1);
            Child2.ChildWrapper.UnRegister(child2);
        }

        /// <summary>
        /// Есть простая иерархия классов:
        ///     PetrolFuelledButNozzleNotHangedTimeoutWarning : FuellingPointWarningModel
        ///     и
        ///     FuellingPointIsUnavailableWarning : FuellingPointWarningModel
        /// В базовом классе инициализирован путь к общему внешнему объекту.
        /// Один потомок подписывается на изменение этого пути, другой использует путь в трекере.
        /// 
        /// CUR: При изменении пути у первого обработчик срабатывает, у второго трекер не пересчитывается.
        /// EXP: Выполняются оба пересчёта.
        /// 
        /// Порядок инициализации такой:
        /// 0. статический конструктор PetrolFuelledButNozzleNotHangedTimeoutWarning
        /// 1. статический конструктор FuellingPointIsUnavailableWarning
        /// 2. конструктор FuellingPointIsUnavailableWarning
        /// 3. конструктор PetrolFuelledButNozzleNotHangedTimeoutWarning
        /// 
        /// Замены:
        /// FuellingPointWarningModel -> AltParent
        /// FuellingPointIsUnavailableWarning -> AltChild1
        /// PetrolFuelledButNozzleNotHangedTimeoutWarning -> AltChild2
        /// Общий внешний объект - AnotherModel.
        /// 
        /// CUR: в подписчик AltChild2 приходит объект AltChild1, падает с InvalidCastException 
        /// </summary>
        [Test]
        [Ignore]
        public void ReuseSamePathInInheritors()
        {
            var t2 = AltChild2.SomeValueProperty; // для вызова статических конструкторов.
            var t1 = AltChild1.ValueProperty;
            using (var child1 = new AltChild1(anotherModel))
            using (var child2 = new AltChild2(anotherModel))
            {
                Assert.AreEqual(anotherModel.Value, child1.Value);
                Rand.ExecuteSeveralTimes(() =>
                {
                    anotherModel.UpdateValue();
                    Assert.AreEqual(anotherModel.Value, child1.Value);
                });
            }
        }
    }

    #region Parent - Child - Grandchild
    //===============================================================//
    // Parent:                                                       //
    // 1. Target1 == Source1                                         //
    //———————————————————————————————————————————————————————————————//
    // Child:                                                        //
    // 1. Target1 == base.Target1 * 2 (Source1 * 2)                  //
    // 2. Target2 == Source2                                         //
    //———————————————————————————————————————————————————————————————//
    // Grandchild:                                                   //
    // 1. Target1 == base.Target1 * Source3 (Source1 * 2 * Source3)  //
    // 2. Target2 == Source2 * Source3                               //
    // 3. Target3 == Source3                                         //
    //———————————————————————————————————————————————————————————————//
    // Child2:                                                       //
    // 1. Target1 == base.Target1 * 5 (Source1 * 5)                  //
    //===============================================================//

    public class Parent : ModelBase<Parent>
    {
        public static readonly DependencyProperty Source1Property = Register(m => m.Source1, 0);

        protected static readonly DependencyPropertyKey Target1PropertyKey = RegisterReadOnly(m => m.Target1, 0);
        public static readonly DependencyProperty Target1Property = Target1PropertyKey.DependencyProperty;

        public static readonly DependenciesTracker<Parent> Tracker;

        static Parent()
        {
            Tracker = new DependenciesTracker<Parent>()
                .AddDependency(Target1PropertyKey, m => m.Source1, Source1Property);
        }

        public int Source1
        {
            get { return (int)GetValue(Source1Property); }
            set { SetValue(Source1Property, value); }
        }

        public int Target1
        {
            get { return (int)GetValue(Target1Property); }
        }
    }

    public class Dummy : Parent { }

    public class Child : Dummy
    {
        public static readonly DependencyProperty Source2Property = Register((Child m) => m.Source2, 0);

        protected static readonly DependencyPropertyKey Target2PropertyKey = RegisterReadOnly((Child m) => m.Target2, 0);
        public static readonly DependencyProperty Target2Property = Target2PropertyKey.DependencyProperty;

        public static readonly IDependenciesTrackerInheritanceWrapper<Child> ChildWrapper;

        static Child()
        {
            ChildWrapper = Tracker.GetWrapperFor<Child>()
                .OverrideDependency<int>(Target1PropertyKey, (m, val) => val() * 2)
                .AddDependency(Target2PropertyKey, m => m.Source2, Source2Property);
        }

        public int Source2
        {
            get { return (int)GetValue(Source2Property); }
            set { SetValue(Source2Property, value); }
        }

        public int Target2
        {
            get { return (int)GetValue(Target2Property); }
        }
    }

    public sealed class ChildOfChild : Child { }

    public class Grandchild : Child
    {
        public static readonly DependencyProperty Source3Property = Register((Grandchild m) => m.Source3, 0);

        private static readonly DependencyPropertyKey Target3PropertyKey = RegisterReadOnly((Grandchild m) => m.Target3, 0);
        public static readonly DependencyProperty Target3Property = Target3PropertyKey.DependencyProperty;

        public static readonly IDependenciesTrackerInheritanceWrapper<Grandchild> GrandchildWrapper;

        static Grandchild()
        {
            GrandchildWrapper = Tracker.GetWrapperFor<Grandchild>()
                .AddDependency(Target3PropertyKey, m => m.Source3, Source3Property)
                .OverrideDependency<int>(Target1PropertyKey, (m, val) => val() * m.Source3, Source3Property)
                .OverrideDependency<int>(Target2PropertyKey, (m, val) => m.Source2 * m.Source3, Source3Property);
        }

        public int Source3
        {
            get { return (int)GetValue(Source3Property); }
            set { SetValue(Source3Property, value); }
        }

        public int Target3
        {
            get { return (int)GetValue(Target3Property); }
        }
    }

    public sealed class ChildOfGrandchild : Grandchild { }

    public sealed class Child2 : Parent
    {
        public static readonly IDependenciesTrackerInheritanceWrapper<Child2> ChildWrapper;

        static Child2()
        {
            ChildWrapper = Tracker.GetWrapperFor<Child2>()
                .OverrideDependency<int>(Target1PropertyKey, (m, val) => val() * 5);
        }
    }

    public abstract class AltParent : ModelBase<AltParent>, IDisposable
    {
        protected static readonly ObjectPath.LinearPath PathToAnotherModel, PathToAnotherModelValue;
        protected readonly AnotherModel Another;

        private static readonly DependenciesTracker<AltParent> Tracker;

        static AltParent()
        {
            Tracker = new DependenciesTracker<AltParent>();
            PathToAnotherModel = ObjectPath.Create<AltParent>(p => p.Another);
            PathToAnotherModelValue = PathToAnotherModel.Combine(AnotherModel.ValueProperty);
        }

        protected AltParent(AnotherModel another)
        {
            Another = another;
            Tracker.Register(this);
        }

        protected static IDependenciesTrackerInheritanceWrapper<TDerived> GetWrapperFor<TDerived>() where TDerived : AltParent
        {
            return Tracker.GetWrapperFor<TDerived>();
        }

        public virtual void Dispose()
        {
            Tracker.UnRegister(this);
        }
    }

    public sealed class AltChild1 : AltParent
    {
        private static readonly IDependenciesTrackerInheritanceWrapper<AltChild1> Tracker;
        private static readonly DependencyPropertyKey ValuePropertyKey = DependencyPropertyHelper<AltChild1>.RegisterReadOnly(m => m.Value, 0);
        public static readonly DependencyProperty ValueProperty = ValuePropertyKey.DependencyProperty;

        static AltChild1()
        {
            Tracker = GetWrapperFor<AltChild1>()
                .AddDependency(ValuePropertyKey, m => m.Another.Value, PathToAnotherModelValue);
        }

        public AltChild1(AnotherModel another)
            : base(another)
        {
            Tracker.Register(this);
        }

        public int Value
        {
            get { return (int)GetValue(ValueProperty); }
        }

        public override void Dispose()
        {
            Tracker.UnRegister(this);
            base.Dispose();
        }
    }

    public sealed class AltChild2 : AltParent
    {
        private static readonly IDependenciesTrackerInheritanceWrapper<AltChild2> Tracker;
        private static readonly DependencyPropertyKey SomeValuePropertyKey = DependencyPropertyHelper<AltChild2>.RegisterReadOnly(m => m.SomeValue, 0);
        public static readonly DependencyProperty SomeValueProperty = SomeValuePropertyKey.DependencyProperty;

        static AltChild2()
        {
            Tracker = GetWrapperFor<AltChild2>()
                .AddDependency(SomeValuePropertyKey, m => 42, PathToAnotherModel.Combine(AnotherModel.Value2Property));
            PathToAnotherModelValue.PathDataChanged += OnAontherModelValueChanged;
        }

        public AltChild2(AnotherModel another)
            : base(another)
        {
            Tracker.Register(this);
            PathToAnotherModelValue.StartTrackingChanges(this);
        }

        private static void OnAontherModelValueChanged(ObjectPath.Path path, DependencyObject dependencyobject)
        {
            var child = (AltChild2)dependencyobject;
            var i = child.Another.Value;
        }

        public int SomeValue
        {
            get { return (int)GetValue(SomeValueProperty); }
        }


        public override void Dispose()
        {
            Tracker.UnRegister(this);
            PathToAnotherModelValue.StopTrackingChanges(this);
            base.Dispose();
        }
    }

    public sealed class AnotherModel : ModelBase<AnotherModel>
    {
        private static readonly DependencyPropertyKey ValuePropertyKey = RegisterReadOnly(m => m.Value, 0);
        public static readonly DependencyProperty ValueProperty = ValuePropertyKey.DependencyProperty;
        public static readonly DependencyProperty Value2Property = Register(m => m.Value2, 0);

        public int Value
        {
            get { return (int)GetValue(ValueProperty); }
            private set { SetValue(ValuePropertyKey, value); }
        }

        public int Value2
        {
            get { return (int)GetValue(Value2Property); }
            set { SetValue(Value2Property, value); }
        }

        public void UpdateValue()
        {
            Value++;
        }
    }
    #endregion
}