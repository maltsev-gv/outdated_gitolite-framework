using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using System.Text;
using System.Windows.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Resto.Framework.Testing.Aspects;
using Resto.Front.Common.Core;

namespace Resto.Framework.Testing
{
    [TestClass]
    [TestContext]
    public abstract class TestBase : ContextBoundObject
    {
        protected MockFactory Mockery;
        public const string MockeryTestContextKey = "$$Mockery";
        public static readonly FieldInfo DispatcherHelperMainDispatcherField;

        private TestContext testContext;
        public TestContext TestContext
        {
            get { return testContext; }
            set
            {
                testContext = value;
                Mockery = new MockFactory(MockBehavior.Strict);
                testContext.Properties.Add(MockeryTestContextKey, Mockery);
            }
        }

        static TestBase()
        {
            DispatcherHelperMainDispatcherField =
                typeof(DispatcherHelper).GetFields(BindingFlags.Static | BindingFlags.NonPublic).Single(fi => fi.Name == "mainDispatcher");
        }

        [TestInitialize]
        public void BaseTestInitialize()
        {
            SetTestPrerequisites();
            TestInitialize();
        }

        [TestCleanup]
        public void BaseTestCleanup()
        {
            TestCleanup();
            ClearTestPrerequisites();
        }

        protected virtual void TestInitialize() { }

        protected virtual void TestCleanup() { }

        private static void ClearTestPrerequisites()
        {
            ClearDispatcherHelperMock();
        }

        private static void ClearDispatcherHelperMock()
        {
            DispatcherHelperMainDispatcherField.SetValue(null, null);
        }

        private void SetTestPrerequisites()
        {
            foreach (var attr in GetTestAttributes())
            {
                if (attr is MockDispatcherHelperAttribute)
                    MockDispatcherHelper();
            }
        }

        private static void MockDispatcherHelper()
        {
            DispatcherHelperMainDispatcherField.SetValue(null, Dispatcher.CurrentDispatcher);
        }


        private Attribute[] GetTestAttributes()
        {
            var testType = GetType();
            var attributes = new List<Attribute>();

            attributes.AddRange(Attribute.GetCustomAttributes(testType));

            var testMethod = testType.GetMethod(TestContext.TestName, BindingFlags.Public | BindingFlags.Instance);
            if (testMethod != null && HasAttribute(testMethod, typeof(TestMethodAttribute)))
            {
                attributes.AddRange(Attribute.GetCustomAttributes(testMethod));
            }
            return attributes.ToArray();
        }

        private static bool HasAttribute(MemberInfo element, Type attributeType)
        {
            return Attribute.GetCustomAttributes(element, attributeType).Length > 0;
        }
    }
}