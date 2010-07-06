using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Moq;
using NUnit.Framework;

namespace Resto.Framework.Testing
{
    [TestFixture]
    public abstract class TestFixtureBase
    {
        protected internal MockFactory Mockery = new MockFactory(MockBehavior.Strict);

        [SetUp]
        public void BaseSetUp()
        {
            SetUp();
        }

        [TearDown]
        public void BaseTearDown()
        {
            TearDown();
        }

        protected virtual void SetUp() { }

        protected virtual void TearDown() { }
    }
}
