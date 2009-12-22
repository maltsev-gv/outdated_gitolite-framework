using System.Windows;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common.DependencyTracking;
using Resto.Framework.Common.ObjectPaths;

namespace Resto.UnitTests.Framework.Common.DependencyTracking
{
    public sealed class AttachedPropsDecl : DependencyObject
    {
        public static readonly DependencyProperty AttachedPropProperty =
            DependencyProperty.RegisterAttached("AttachedProp", typeof(string), typeof(AttachedPropsDecl),
                new PropertyMetadata(""));

        public static string GetAttachedProp(DependencyObject obj)
        {
            return (string)obj.GetValue(AttachedPropProperty);
        }

        public static void SetAttachedProp(DependencyObject obj, string value)
        {
            obj.SetValue(AttachedPropProperty, value);
        }
    }

    public sealed class AttachedPropsHolder : ModelBase<AttachedPropsHolder>
    {
        private static readonly DependencyPropertyKey UpperStringPropertyKey = RegisterReadOnly(m => m.UpperString);
        public static readonly DependencyProperty UpperStringProperty = UpperStringPropertyKey.DependencyProperty;

        public string UpperString
        {
            get { return (string)GetValue(UpperStringProperty); }
        }

        private static readonly DependenciesTracker<AttachedPropsHolder> tracker;

        static AttachedPropsHolder()
        {
            tracker = new DependenciesTracker<AttachedPropsHolder>();

            tracker.AddDependency(UpperStringPropertyKey,
                                  m => AttachedPropsDecl.GetAttachedProp(m).ToUpper(),
                                  AttachedPropsDecl.AttachedPropProperty.CreatePath());
        }

        public AttachedPropsHolder(bool register)
        {
            if (register)
                tracker.Register(this);
        }

        public void Register()
        {
            tracker.Register(this);
        }
    }

    [TestClass]
    public sealed class AttachedProps
    {
        [TestMethod]
        public void DependencyFromAttachedPropertiesTest()
        {
            var obj = new AttachedPropsHolder(true);

            Assert.AreEqual("", obj.UpperString);

            AttachedPropsDecl.SetAttachedProp(obj, "foo");
            Assert.AreEqual("FOO", obj.UpperString);

            AttachedPropsDecl.SetAttachedProp(obj, "bar");
            Assert.AreEqual("BAR", obj.UpperString);
        }

        [TestMethod]
        public void DependencyFromAttachedProperty_DelayedRegistrationTest()
        {
            var obj = new AttachedPropsHolder(false);

            Assert.IsNull(obj.UpperString);

            AttachedPropsDecl.SetAttachedProp(obj, "foo");
            Assert.IsNull(obj.UpperString);

            obj.Register();
            Assert.AreEqual("FOO", obj.UpperString);

            AttachedPropsDecl.SetAttachedProp(obj, "bar");
            Assert.AreEqual("BAR", obj.UpperString);
        }
    }
}
