using System;
using System.Linq.Expressions;
using System.Windows;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Common.DependencyPropertyWrappers;

namespace Resto.UnitTests.Framework.Common.DependencyPropertyWrappers
{
    [TestFixture]
    public sealed class DependencyPropertyWrapperTest
    {
        [Test]
        public void WrappersCacheTest()
        {
            var wrapper1 = DependencyPropertyWrapper.GetWrapperFor(Model.RegularPropProperty);
            var wrapper2 = DependencyPropertyWrapper.GetWrapperFor(Model.RegularPropProperty);

            Assert.AreSame(wrapper1, wrapper2);


            wrapper1 = DependencyPropertyWrapper.GetWrapperFor(Model.ExtraPropProperty);
            wrapper2 = DependencyPropertyWrapper.GetWrapperFor(Model.ExtraPropProperty);

            Assert.AreSame(wrapper1, wrapper2);
        }

        [Test]
        public void WrapperOfPropertyWithRegularMetadataTest()
        {
            var wrapper = DependencyPropertyWrapper.GetWrapperFor(Model.RegularPropProperty);
            WrapperSubscribeTest(wrapper, (model, i) => model.RegularProp = i);
        }

        [Test]
        public void WrapperOfPropertyWithHandleChangesMetadataTest()
        {
            var wrapper = DependencyPropertyWrapper.GetWrapperFor(Model.ExtraPropProperty);
            WrapperSubscribeTest(wrapper, (model,i) => model.ExtraProp = i);
        }

        /// <summary>
        /// Тест по мотивам бага RMS-15131
        /// </summary>
        [Test]
        public void WrapperOfBaseModelProperty1()
        {
            var wrapper = DependencyPropertyWrapper.GetWrapperFor(AbstractBaseModel.DeletedProperty);

            AbstractBaseModel first = new ChildModel();
            AbstractBaseModel second = new GrandChildModel();

            PropertyChangedCallback callbackTotal = (o, args) => { };

            wrapper.AddValueChanged(first, callbackTotal);
            wrapper.AddValueChanged(second, callbackTotal);

            wrapper.RemoveValueChanged(first, callbackTotal);
            wrapper.RemoveValueChanged(second, callbackTotal);
        }

        /// <summary>
        /// Тест по мотивам бага RMS-17981
        /// </summary>
        [Test]
        public void WrapperOfBaseModelProperty2()
        {
            var b = new Base();
            var d = new Derived();

            var metadata = DependencyPropertyWrapper.GetWrapperFor(Base.FooProperty);

            var baseClassCallbackCounter = 0;
            var derivedClassCallbackCounter = 0;

            PropertyChangedCallback baseClassCallback = (_1, _2) => baseClassCallbackCounter++;
            PropertyChangedCallback derivedClassCallback = (_1, _2) => derivedClassCallbackCounter++;

            metadata.AddValueChanged(b, baseClassCallback);
            metadata.AddValueChanged(d, derivedClassCallback);

            d.Foo = 1;

            metadata.RemoveValueChanged(b, baseClassCallback);
            metadata.RemoveValueChanged(d, derivedClassCallback);

            Assert.AreEqual(0, baseClassCallbackCounter);
            Assert.AreEqual(1, derivedClassCallbackCounter);
        }

        private static void WrapperSubscribeTest(IDependencyPropertyWrapper wrapper, Action<Model, int> setPropValue)
        {
            var counter1 = 0;
            var counter2 = 0;

// ReSharper disable AccessToModifiedClosure
            PropertyChangedCallback callback1 = (o, args) => counter1++;
            PropertyChangedCallback callback2 = (o, args) => counter2++;
// ReSharper restore AccessToModifiedClosure

            var model1 = new Model();
            var model2 = new Model();

            wrapper.AddValueChanged(model1, callback1);
            wrapper.AddValueChanged(model1, callback2);
            wrapper.AddValueChanged(model1, callback1);
            wrapper.AddValueChanged(model2, callback2);

            Assert.AreEqual(0, counter1);
            Assert.AreEqual(0, counter2);


            setPropValue(model1, 1);
            setPropValue(model2, 1);
            Assert.AreEqual(1, counter1);
            Assert.AreEqual(2, counter2);

            counter1 = 0;
            counter2 = 0;


            setPropValue(model1, 2);
            setPropValue(model1, 3);
            setPropValue(model2, 3);
            Assert.AreEqual(2, counter1);
            Assert.AreEqual(3, counter2);

            counter1 = 0;
            counter2 = 0;


            wrapper.RemoveValueChanged(model1, callback1);
            setPropValue(model1, 5);
            setPropValue(model2, 5);
            Assert.AreEqual(1, counter1);
            Assert.AreEqual(2, counter2);

            counter1 = 0;
            counter2 = 0;


            wrapper.RemoveValueChanged(model1, callback1);
            setPropValue(model1, 6);
            setPropValue(model2, 6);
            Assert.AreEqual(0, counter1);
            Assert.AreEqual(2, counter2);

            counter1 = 0;
            counter2 = 0;


            wrapper.RemoveValueChanged(model1, callback2);
            setPropValue(model1, 7);
            setPropValue(model2, 7);
            Assert.AreEqual(0, counter1);
            Assert.AreEqual(1, counter2);

            counter1 = 0;
            counter2 = 0;


            wrapper.RemoveValueChanged(model2, callback2);
            setPropValue(model1, 9);
            setPropValue(model2, 9);
            Assert.AreEqual(0, counter1);
            Assert.AreEqual(0, counter2);
        }

        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void DpWithRegularMetadataWithoutDpPropertyWrapperTest()
        {
            DependencyPropertyWrapper.GetWrapperFor(DpWithRegularMetadataWithoutDpPropertyWrapper.FooProperty);
        }
    }

    public sealed class Model : DependencyObject
    {
        public static readonly DependencyProperty RegularPropProperty =
            DependencyProperty.Register("RegularProp", typeof(int), typeof(Model), new PropertyMetadata());


        public static readonly DependencyProperty ExtraPropProperty =
            DependencyProperty.Register("ExtraProp", typeof(int), typeof(Model), new HandleChangesPropertyMetadata());


        public int RegularProp
        {
            get { return (int)GetValue(RegularPropProperty); }
            set { SetValue(RegularPropProperty, value); }
        }

        public int ExtraProp
        {
            get { return (int)GetValue(ExtraPropProperty); }
            set { SetValue(ExtraPropProperty, value); }
        }
    }

    abstract class AbstractBaseModel : DependencyObject
    {
        internal static readonly DependencyPropertyKey DeletedPropertyKey = RegisterReadOnly(o => o.Deleted, false);
        public static readonly DependencyProperty DeletedProperty = DeletedPropertyKey.DependencyProperty;

        public bool Deleted
        {
            get { return (bool)GetValue(DeletedProperty); }
            private set { SetValue(DeletedPropertyKey, value); }
        }

        public void SwitchDeleted()
        {
            Deleted = !Deleted;
        }

        static DependencyPropertyKey RegisterReadOnly<TProp>(Expression<Func<AbstractBaseModel, TProp>> expression, TProp defaultValue)
        {
            var memberExpr = (MemberExpression)(expression.Body);
            return DependencyProperty.RegisterReadOnly(memberExpr.Member.Name, typeof(TProp), typeof(AbstractBaseModel), new HandleChangesPropertyMetadata(defaultValue));
        }
    }

    class ChildModel : AbstractBaseModel { }

    class GrandChildModel : ChildModel { }

    public class Base : ModelBase<Base>
    {
        public static readonly DependencyProperty FooProperty = Register(m => m.Foo, new HandleChangesPropertyMetadata(0));

        public int Foo
        {
            get { return (int)GetValue(FooProperty); }
            set { SetValue(FooProperty, value); }
        }   
    }

    public sealed class Derived : Base
    {}

    public sealed class DpWithRegularMetadataWithoutDpPropertyWrapper : DependencyObject
    {
        // DependencyProperty регистрируется с обычными метаданными (не HandleChangesPropertyMetadata),
        // но обёртки в виде свойства нет.
        public static readonly DependencyProperty FooProperty =
            DependencyProperty.Register("Foo", typeof(string), typeof(DpWithRegularMetadataWithoutDpPropertyWrapper));
    }
}
