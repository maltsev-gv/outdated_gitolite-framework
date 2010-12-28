using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    [UiDispatcherMock]
    public class PropertyMetadataWithFeedbackTest : TestFixtureBase
    {
        private static readonly DependencyProperty Dp = DependencyProperty.RegisterAttached("TestName", typeof(DoValue), typeof(Do), new PropertyMetadataWithFeedback());

        [Test]
        public void PropertyMetadataWithFeedback_GetReferenceBy()
        {
            var do1 = new Do();
            var do2 = new Do();
            var doValue1 = new DoValue();
            var doValue2 = new DoValue();
            do1.SetValue(Dp, doValue1);
            do2.SetValue(Dp, doValue1);
            var refs1 = PropertyMetadataWithFeedback.GetReferenceBy(doValue1, Dp);
            var refs2 = PropertyMetadataWithFeedback.GetReferenceBy(doValue2, Dp);
            EnumerableAssert.AreEquivalent(new[] { do1, do2 }, refs1);
            CollectionAssert.IsEmpty(refs2);

            do2.SetValue(Dp, doValue2);
            refs1 = PropertyMetadataWithFeedback.GetReferenceBy(doValue1, Dp);
            refs2 = PropertyMetadataWithFeedback.GetReferenceBy(doValue2, Dp);
            EnumerableAssert.AreEquivalent(new[] { do1 }, refs1);
            EnumerableAssert.AreEquivalent(new[] { do2 }, refs2);

            do2.ClearValue(Dp);
            refs1 = PropertyMetadataWithFeedback.GetReferenceBy(doValue1, Dp);
            refs2 = PropertyMetadataWithFeedback.GetReferenceBy(doValue2, Dp);
            EnumerableAssert.AreEquivalent(new[] { do1 }, refs1);
            CollectionAssert.IsEmpty(refs2);
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void PropertyMetadataWithFeedback_RegisterPropertyWithNonDpPropertyType()
        {
            DependencyProperty.Register("TestValue", typeof(int), typeof(Do), new PropertyMetadataWithFeedback());
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void PropertyMetadataWithFeedback_GetReferenceByForWrongDependencyProperty()
        {
            PropertyMetadataWithFeedback.GetReferenceBy(new DoValue(), FrameworkElement.TagProperty);
        }

        [Test]
        [ExpectedException(typeof(InvalidOperationException))]
        public void PropertyMetadataWithFeedback_GetReferenceByForWrongObject()
        {
            PropertyMetadataWithFeedback.GetReferenceBy(new DependencyObject(), Dp);
        }

        private class Do : DependencyObject { }
        private class DoValue : DependencyObject { }
    }
}
