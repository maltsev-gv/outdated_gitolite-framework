using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Data;

namespace Resto.Framework.Testing
{
    public static class EnumerableAssert
    {
        public static bool CompareById<U, V>(IEnumerable<U> expected, IEnumerable<V> actual)
            where U : IEntity
            where V : IEntity
        {
            var actualEnumerator = actual.GetEnumerator();
            foreach (U u in expected)
            {
                if (!actualEnumerator.MoveNext())
                    return false;
                var v = actualEnumerator.Current;
                if (u.Id != v.Id)
                    return false;
            }
            return !actualEnumerator.MoveNext();
        }

        public static bool Compare<T>(IEnumerable<T> expected, IEnumerable<T> actual)
        {
            var actualEnumerator = actual.GetEnumerator();
            foreach (var exp in expected)
            {
                if (!actualEnumerator.MoveNext())
                    return false;
                if (!exp.Equals(actualEnumerator.Current))
                    return false;
            }
            return !actualEnumerator.MoveNext();
        }

        public static void AreEqualById<U, V>(IEnumerable<U> expected, IEnumerable<V> actual)
            where U : IEntity
            where V : IEntity
        {
            AreEqual(expected, actual, (u, v) => (Equals(u, default(U)) && Equals(v, default(V)))
                                              || (!Equals(u, default(U)) && !Equals(v, default(V)) && u.Id == v.Id));
        }

        public static void AreEqual<U>(IEnumerable<U> expected, IEnumerable<U> actual)
        {
            AreEqual(expected, actual, (u, v) => Equals(u, v));
        }

        public static void AreEqual<U, V>(IEnumerable<U> expected, IEnumerable<V> actual, Func<U, V, bool> predicate)
        {
            var actualEnumerator = actual.GetEnumerator();
            var position = 0;
            foreach (U u in expected)
            {
                Assert.IsTrue(actualEnumerator.MoveNext(), ActualCollectionShorterThanExpectedMessage());
                var v = actualEnumerator.Current;
                Assert.IsTrue(predicate(u, v), ElementsNotEqualMessage(u, v, position));
                position++;
            }
            Assert.IsFalse(actualEnumerator.MoveNext(), ActualCollectionLongerThanExpectedMessage());
        }

        public static void AreEquivalent<U, V>(IEnumerable<U> expected, IEnumerable<V> actual)
        {
            AreEquivalent(expected, actual, (u, v) => Equals(u, v));
        }

        public static void AreEquivalent<U, V>(IEnumerable<U> expected, IEnumerable<V> actual, Func<U, V, bool> predicate)
        {
            Assert.AreEqual(expected.Count(), actual.Count(), CollectionsHasDifferentLength(expected.Count(), actual.Count()));
            var expectedList = new List<U>(expected);

            foreach (var act in actual)
            {
                var finded = expectedList.Find(item => predicate(item, act));
                Assert.AreNotEqual(null, finded, ElementNotInActualCollectionMessage(act));
                expectedList.Remove(finded);
            }
        }

        private static string ActualCollectionShorterThanExpectedMessage()
        {
            return "Actual collection is shorter than expected one";
        }

        private static string CollectionsHasDifferentLength(int expectedLength, int actualLength)
        {
            return String.Format("Collections has different length. Expected collection length: {0}. Actual collection length: {1}.",
                expectedLength, actualLength);
        }

        private static string ElementNotInActualCollectionMessage(object u)
        {
            return String.Format("Element {0} isn't in expected collection.", u);
        }

        private static string ElementsNotEqualMessage(object u, object v, int position)
        {
            return String.Format("Element {0} at position {2} in actual collection isn't equal to element {1} in expected one", v, u, position);
        }

        private static string ActualCollectionLongerThanExpectedMessage()
        {
            return "Actual collection is longer than expected one";
        }
    }
}
