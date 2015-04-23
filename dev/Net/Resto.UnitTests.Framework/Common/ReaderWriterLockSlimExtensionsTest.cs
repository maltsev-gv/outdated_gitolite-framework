using System;
using System.Threading;

using NUnit.Framework;

using Resto.Framework.Common;

namespace Resto.UnitTests.Framework.Common
{
    [TestFixture]
    public sealed class ReaderWriterLockSlimExtensionsTest
    {
        [Test]
        public void Creation_NullArg()
        {
            ReaderWriterLockSlim nullLock = null;

            Assert.That(() => nullLock.GetReadLock(), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => nullLock.GetUpgradeableReadLock(), Throws.InstanceOf<ArgumentNullException>());
            Assert.That(() => nullLock.GetWriteLock(), Throws.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public void ReadLock()
        {
            var gate = new ReaderWriterLockSlim();

            using (gate.GetReadLock())
            {
                Assert.IsTrue(gate.IsReadLockHeld);
            }

            Assert.IsFalse(gate.IsReadLockHeld);
        }

        [Test]
        public void UpgradeableReadLock()
        {
            var gate = new ReaderWriterLockSlim();

            using (gate.GetUpgradeableReadLock())
            {
                Assert.IsTrue(gate.IsUpgradeableReadLockHeld);
            }

            Assert.IsFalse(gate.IsUpgradeableReadLockHeld);
        }

        [Test]
        public void WriteLock()
        {
            var gate = new ReaderWriterLockSlim();

            using (gate.GetWriteLock())
            {
                Assert.IsTrue(gate.IsWriteLockHeld);
            }

            Assert.IsFalse(gate.IsWriteLockHeld);
        }
    }
}