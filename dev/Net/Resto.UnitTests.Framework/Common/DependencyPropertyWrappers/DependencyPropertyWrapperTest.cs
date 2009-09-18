using System;
using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;
using Resto.Framework.Common.DependencyPropertyWrappers;

namespace Resto.UnitTests.Framework.Common.DependencyPropertyWrappers
{
    [TestClass]
    public sealed class DependencyPropertyWrapperTest
    {
        [TestMethod]
        public void WrappersCacheTest()
        {
            var wrapper1 = DependencyPropertyWrapper.GetWrapperFor(Model.RegularPropProperty);
            var wrapper2 = DependencyPropertyWrapper.GetWrapperFor(Model.RegularPropProperty);

            Assert.AreSame(wrapper1, wrapper2);


            wrapper1 = DependencyPropertyWrapper.GetWrapperFor(Model.ExtraPropProperty);
            wrapper2 = DependencyPropertyWrapper.GetWrapperFor(Model.ExtraPropProperty);

            Assert.AreSame(wrapper1, wrapper2);
        }

        [TestMethod]
        public void WrapperOfPropertyWithRegularMetadataTest()
        {
            var wrapper = DependencyPropertyWrapper.GetWrapperFor(Model.RegularPropProperty);
            WrapperSubscribeTest(wrapper, (model, i) => model.RegularProp = i);
        }

        [TestMethod]
        public void WrapperOfPropertyWithHandleChangesMetadataTest()
        {
            var wrapper = DependencyPropertyWrapper.GetWrapperFor(Model.ExtraPropProperty);
            WrapperSubscribeTest(wrapper, (model,i) => model.ExtraProp = i);
        }

        private static void WrapperSubscribeTest(IDependencyPropertyWrapper wrapper, Action<Model, int> setPropValue)
        {
            var indicator1 = false;
            var indicator2 = false;

            PropertyChangedCallback callback1 = (o, args) => indicator1 = true;
            PropertyChangedCallback callback2 = (o, args) => indicator2 = true;

            var model = new Model();

            wrapper.AddValueChanged(model, callback1);
            wrapper.AddValueChanged(model, callback2);

            Assert.IsFalse(indicator1);
            Assert.IsFalse(indicator2);


            setPropValue(model, 1);
            Assert.IsTrue(indicator1);
            Assert.IsTrue(indicator2);

            indicator1 = false;
            indicator2 = false;


            setPropValue(model, 3);
            Assert.IsTrue(indicator1);
            Assert.IsTrue(indicator2);

            indicator1 = false;
            indicator2 = false;


            wrapper.RemoveValueChanged(model, callback1);
            setPropValue(model, 5);
            Assert.IsFalse(indicator1);
            Assert.IsTrue(indicator2);

            indicator2 = false;


            wrapper.RemoveValueChanged(model, callback2);
            setPropValue(model, 7);
            Assert.IsFalse(indicator1);
            Assert.IsFalse(indicator2);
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
}
