using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

using JetBrains.Annotations;

using Microsoft.Practices.ObjectBuilder2;

using Moq;
using NUnit.Framework;

using Resto.Framework.Common;
using Resto.Framework.Testing.Aspects;

namespace Resto.Framework.Testing
{
    [TestFixture]
    public abstract class TestFixtureBase
    {
        private static readonly MethodInfo ResetLazyObjectsMethod = typeof(LazyObject).GetMethod("ResetAll", BindingFlags.NonPublic | BindingFlags.Static);
        private static readonly object[] ResetLazyObjectsMethodArgs = new object[0];

        [CanBeNull]
        private List<CustomActionsMockAttribute> testFixtureCustomActions;

        [CanBeNull]
        private List<UnityMockAttribute> testFixtureUnityMocks;

        [CanBeNull]
        private List<FieldInfo> fieldsToMock; 

        protected internal MockFactory Mockery;

        [SetUp]
        public void BaseSetUp()
        {
            Mockery = new MockFactory(MockBehavior.Strict);
            GetFieldsToMock().ForEach(fi => fi.SetValue(this, Mockery.Create(fi.FieldType).Object));

            GetUnityMockAttributes().ForEach(a => a.BeforeTest(Mockery));
            GetCustomActionsMockAttributes().ForEach(a => a.BeforeTest(Mockery));

            SetUp();
        }

        [TearDown]
        public void BaseTearDown()
        {
            TearDown();
            
            GetCustomActionsMockAttributes().ForEach(a => a.AfterTest());
            GetUnityMockAttributes().ForEach(a => a.AfterTest());

            GetFieldsToMock().ForEach(fi => fi.SetValue(this, null));
            Mockery = null;

            ResetLazyObjectsMethod.Invoke(null, ResetLazyObjectsMethodArgs);
        }

        protected virtual void SetUp()
        {}

        protected virtual void TearDown()
        {}

        [NotNull]
        private IEnumerable<CustomActionsMockAttribute> GetCustomActionsMockAttributes()
        {
            return
                testFixtureCustomActions ??
                (testFixtureCustomActions = GetType()
                    .GetCustomAttributes(typeof(CustomActionsMockAttribute), true)
                    .Cast<CustomActionsMockAttribute>()
                    .ToList());
        }

        [NotNull]
        private IEnumerable<UnityMockAttribute> GetUnityMockAttributes()
        {
            return
                testFixtureUnityMocks ??
                (testFixtureUnityMocks = GetType()
                    .GetCustomAttributes(typeof(UnityMockAttribute), true)
                    .Cast<UnityMockAttribute>()
                    .ToList());
        }

        [NotNull]
        private IEnumerable<FieldInfo> GetFieldsToMock()
        {
            return
                fieldsToMock ??
                (fieldsToMock = GetFields(GetType())
                    .Where(fi => fi.IsDefined(typeof(MockFieldAttribute), true))
                    .ToList());
        }

        [NotNull]
        private static IEnumerable<FieldInfo> GetFields([NotNull] Type type)
        {
            Debug.Assert(typeof(TestFixtureBase).IsAssignableFrom(type));
            Debug.Assert(type != typeof(TestFixtureBase));

            var typeFields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            return type.BaseType == typeof(TestFixtureBase) ? typeFields : typeFields.Concat(GetFields(type.BaseType));
        } 
    }
}