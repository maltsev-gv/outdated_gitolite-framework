using System;
using NUnit.Framework;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common
{
    /// <summary>
    /// Summary description for IntervalTest
    /// </summary>
    [TestFixture]
    public class IntervalTest
    {

        #region ctor tests

        
        [Test]
        [ExpectedException(typeof(ArgumentException))]
        public void Interval_Ctor_ArgumentException_StartGreaterThanEnd()
        {
            var now = DateTime.Now;
            new Interval<DateTime>(now.AddDays(1), now);
        }
        
        
        [Test]
        public void Interval_Ctor_Success()
        {
            var now = DateTime.Now;

            var start = now;
            var end = now.AddDays(1);

            var interval = new Interval<DateTime>(start, end);
            Assert.AreEqual(start, interval.Start);
            Assert.AreEqual(end, interval.End);
        }

        
        [Test]
        public void Interval_Ctor_CreateOnePointInterval_Success()
        {
            var now = DateTime.Now;
            var interval = new Interval<DateTime>(now, now);
            Assert.AreEqual(now, interval.Start);
            Assert.AreEqual(now, interval.End);
        }

        #endregion

        #region IsIncluded(Interval) tests

        
        [Test]
        public void Interval_IsIncluded_True_ProperlyIncluded()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(+12));
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Assert.IsTrue(testingInterval.IsIncluded(paramInterval));
        }

        
        [Test]
        public void Interval_IsIncluded_True_ImproperlyIncluded_TwoIntervalsEquals()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));
            var testingInterval = new Interval<DateTime>(start, end);
            var paramInterval = new Interval<DateTime>(start, end);
            Assert.IsTrue(testingInterval.IsIncluded(paramInterval));
        }

        
        [Test]
        public void Interval_IsIncluded_True_ProperlyIncluded_StartPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start, end);
            var paramInterval = new Interval<DateTime>(start, end.AddMilliseconds(10));

            Assert.IsTrue(testingInterval.IsIncluded(paramInterval));
        }

        
        [Test]
        public void Interval_IsIncluded_True_ProperlyIncluded_EndPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start, end);
            var paramInterval = new Interval<DateTime>(start.AddMilliseconds(-10), end);

            Assert.IsTrue(testingInterval.IsIncluded(paramInterval));
        }

        
        [Test]
        public void Interval_IsIncluded_False_ProperlyIncludes()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(+12));
            Assert.IsFalse(testingInterval.IsIncluded(paramInterval));
        }

        
        [Test]
        public void Interval_IsIncluded_False_ProperlyIntersects()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-25), now.AddMilliseconds(+23));
            Assert.IsFalse(testingInterval.IsIncluded(paramInterval));
        }

        
        [Test]
        public void Interval_IsIncluded_False_ProperlyIntersects_EndPointsEqual()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-25), now.AddMilliseconds(24));
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Assert.IsFalse(testingInterval.IsIncluded(paramInterval));
        }

        
        [Test]
        public void Interval_IsIncluded_False_ProperlyIntersects_StartPointsEqual()
        {
            var now = DateTime.Now;
            var interval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(25));
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Assert.IsFalse(interval.IsIncluded(paramInterval));
        }

        #endregion

        #region IsIncluded(Point pt1, Point pt2) tests

        
        [Test]
        public void Interval_Point_IsIncluded_True_ProperlyIncluded()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(12));

            var start = now.AddMilliseconds(-24);
            var end = now.AddMilliseconds(24);

            Assert.IsTrue(testingInterval.IsIncluded(start, end));
        }

        
        [Test]
        public void Interval_IsIncluded_Point_True_ImproperlyIncluded_TwoIntervalsEquals()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(testingInterval.IsIncluded(start, end));
        }

        
        [Test]
        public void Interval_IsIncluded_Point_True_ProperlyIncluded_StartPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start, end);

            var paramEnd = end.AddMilliseconds(10);

            Assert.IsTrue(testingInterval.IsIncluded(start, paramEnd));
        }

        
        [Test]
        public void Interval_IsIncluded_Point_True_ProperlyIncluded_EndPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start, end);

            var paramStart = start.AddMilliseconds(-10);

            Assert.IsTrue(testingInterval.IsIncluded(paramStart, end));
        }

        
        [Test]
        public void Interval_IsIncluded_Point_False_ProperlyIncludes()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            var start = now.AddMilliseconds(-12);
            var end = now.AddMilliseconds(+12);

            Assert.IsFalse(testingInterval.IsIncluded(start, end));
        }

        
        [Test]
        public void Interval_IsIncluded_Point_False_ProperlyIntersects()
        {
            var now = DateTime.Now;

            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            var start = now.AddMilliseconds(-25);
            var end = now.AddMilliseconds(+23);


            Assert.IsFalse(testingInterval.IsIncluded(start, end));
        }

        
        [Test]
        public void Interval_IsIncluded_Point_False_ProperlyIntersects_EndPointsEqual()
        {
            var now = DateTime.Now;

            var end = now.AddMilliseconds(24);

            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-25), end);

            var paramStart = now.AddMilliseconds(-24);

            Assert.IsFalse(testingInterval.IsIncluded(paramStart, end));
        }

        [Test]
        public void Interval_IsIncluded_Point_False_ProperlyIntersects_StartPointsEqual()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(-24);

            var testingInterval = new Interval<DateTime>(start, now.AddMilliseconds(25));

            var paramEnd = now.AddMilliseconds(24);

            Assert.IsFalse(testingInterval.IsIncluded(start, paramEnd));
        }

        #endregion

        #region Includes(Interval) tests

        
        [Test]
        public void Interval_Includes_True_ProperlyIncludes()
        {
            var now = DateTime.Now;

            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(12));

            Assert.IsTrue(testingInterval.Includes(paramInterval));
        }

        
        [Test]
        public void Interval_Includes_True_ImproperlyIncludes_TwoIntervalsEquals()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));
            var testingInterval = new Interval<DateTime>(start, end);
            var paramInterval = new Interval<DateTime>(start, end);
            Assert.IsTrue(testingInterval.Includes(paramInterval));
        }

        
        [Test]
        public void Interval_Includes_True_ProperlyIncludes_StartPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start, end.AddMilliseconds(10));
            var paramInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(testingInterval.Includes(paramInterval));
        }

        
        [Test]
        public void Interval_Includes_True_ProperlyIncludes_EndPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start.AddMilliseconds(-10), end);
            var paramInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(testingInterval.Includes(paramInterval));
        }

        
        [Test]
        public void Interval_Includes_False_ProperlyIncluded()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(+12));
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            Assert.IsFalse(testingInterval.Includes(paramInterval));
        }

        
        [Test]
        public void Interval_Includes_False_ProperlyIntersects()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-25), now.AddMilliseconds(23));
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            Assert.IsFalse(testingInterval.Includes(paramInterval));
        }

        
        [Test]
        public void Interval_Includes_False_ProperlyIntersects_EndPointsEqual()
        {
            var now = DateTime.Now;
            var end = now.AddMilliseconds(24);

            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), end);
            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(-25), end);

            Assert.IsFalse(testingInterval.Includes(paramInterval));
        }

        
        [Test]
        public void Interval_Includes_False_ProperlyIntersects_StartPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-24);
            var testingInterval = new Interval<DateTime>(start, now.AddMilliseconds(24));
            var paramInterval = new Interval<DateTime>(start, now.AddMilliseconds(25));

            Assert.IsFalse(testingInterval.Includes(paramInterval));
        }

        #endregion

        #region Includes(Point start, Point end) tests

        
        [Test]
        public void Interval_Includes_Point_True_ProperlyIncludes()
        {
            var now = DateTime.Now;

            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            var start = now.AddMilliseconds(-12);
            var end = now.AddMilliseconds(+12);

            Assert.IsTrue(testingInterval.Includes(start, end));
        }

        
        [Test]
        public void Interval_Includes_Point_True_ImproperlyIncludes_TwoIntervalsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(testingInterval.Includes(start, end));
        }

        
        [Test]
        public void Interval_Includes_Point_True_ProperlyIncludes_StartPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start, end.AddMilliseconds(10));

            Assert.IsTrue(testingInterval.Includes(start, end));
        }

        
        [Test]
        public void Interval_Includes_Point_True_ProperlyIncludes_EndPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(10, 50));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(51, 100));

            var testingInterval = new Interval<DateTime>(start.AddMilliseconds(-10), end);

            Assert.IsTrue(testingInterval.Includes(start, end));
        }

        
        [Test]
        public void Interval_Includes_Point_False_ProperlyIncluded()
        {
            var now = DateTime.Now;
            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(+12));

            var start = now.AddMilliseconds(-24);
            var end = now.AddMilliseconds(24);

            Assert.IsFalse(testingInterval.Includes(start, end));
        }

        
        [Test]
        public void Interval_Includes_Point_False_ProperlyIntersects()
        {
            var now = DateTime.Now;

            var testingInterval = new Interval<DateTime>(now.AddMilliseconds(-25), now.AddMilliseconds(+23));

            var start = now.AddMilliseconds(-24);
            var end = now.AddMilliseconds(24);

            Assert.IsFalse(testingInterval.Includes(start, end));
        }

        
        [Test]
        public void Interval_Includes_Point_False_ProperlyIntersects_EndPointsEqual()
        {
            var now = DateTime.Now;

            var end = now.AddMilliseconds(24);

            var interval = new Interval<DateTime>(now.AddMilliseconds(-24), end);

            var start = now.AddMilliseconds(-25);

            Assert.IsFalse(interval.Includes(start, end));
        }

        
        [Test]
        public void Interval_Includes_Point_False_ProperlyIntersects_StartPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-24);

            var interval = new Interval<DateTime>(start, now.AddMilliseconds(24));
            var paramEnd = now.AddMilliseconds(25);

            Assert.IsFalse(interval.Includes(start, paramEnd));
        }

        #endregion

        #region Includes(Point pt)

        
        [Test]
        public void Interval_IntervalIncludesInnerPoint_True()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now.AddMilliseconds(-Rand.GetRandomInt32(6, 10)),
                                                                 now.AddMilliseconds(Rand.GetRandomInt32(6, 10)));

            var point = now.AddMilliseconds(Rand.GetRandomInt32(-5, 5));

            Assert.IsTrue(interval.Includes(point));
        }

        
        [Test]
        public void Interval_IntervalIncludesOwnStartPoint_True()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(-Rand.GetRandomInt32(1, 10));
            var interval = new Interval<DateTime>(start,
                                                                 now.AddMilliseconds(Rand.GetRandomInt32(1, 10)));

            Assert.IsTrue(interval.Includes(start));
        }

        
        [Test]
        public void Interval_IntervalIncludesOwnEndPoint_True()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(-Rand.GetRandomInt32(1, 10));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(1, 10));
            var interval = new Interval<DateTime>(start, end);

            Assert.IsTrue(interval.Includes(end));
        }

        
        [Test]
        public void Interval_PointIncludesPoint_True()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now, now);

            Assert.IsTrue(interval.Includes(now));
        }

        [Test]
        public void Interval_IntervalIncludesPoint_PointAtLeftSideOfInterval_False()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now.AddMilliseconds(-Rand.GetRandomInt32(1, 10)),
                                                                 now.AddMilliseconds(Rand.GetRandomInt32(1, 10)));

            var point = now.AddMilliseconds(-Rand.GetRandomInt32(11, 20));

            Assert.IsFalse(interval.Includes(point));
        }

        
        [Test]
        public void Interval_IntervalIncludesPoint_PointAtRightSideOfInterval_False()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now.AddMilliseconds(-Rand.GetRandomInt32(1, 10)),
                                                                 now.AddMilliseconds(Rand.GetRandomInt32(1, 10)));

            var point = now.AddMilliseconds(Rand.GetRandomInt32(11, 20));

            Assert.IsFalse(interval.Includes(point));
        }

        
        [Test]
        public void Interval_PointIncludesPoint_PointAtLeftSideOfInterval_False()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now, now);

            var point = now.AddMilliseconds(-Rand.GetRandomInt32(1, 20));

            Assert.IsFalse(interval.Includes(point));
        }

        
        [Test]
        public void Interval_PointIncludesPoint_PointAtRightSideOfInterval_False()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now, now);

            var point = now.AddMilliseconds(Rand.GetRandomInt32(1, 20));

            Assert.IsFalse(interval.Includes(point));
        }

        #endregion

        
        [Test]
        public void Interval_Intersects_False_IntervalAtLeftSide()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now.AddMilliseconds(Rand.GetRandomInt32(-5, -1)),
                                                                 now.AddMilliseconds(Rand.GetRandomInt32(1, 1000)));

            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(Rand.GetRandomInt32(-20, -10)),
                                                                      now.AddMilliseconds(Rand.GetRandomInt32(-10, -6)));

            Assert.IsFalse(interval.Intersects(paramInterval));
            Assert.IsFalse(paramInterval.Intersects(interval));
        }

        
        [Test]
        public void Interval_Intersects_False_IntervalAtRightSide()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now.AddMilliseconds(Rand.GetRandomInt32(-5, -1)),
                                                                 now.AddMilliseconds(Rand.GetRandomInt32(1, 1000)));

            var paramInterval = new Interval<DateTime>(now.AddMilliseconds(Rand.GetRandomInt32(1001, 1010)),
                                                                      now.AddMilliseconds(Rand.GetRandomInt32(1010, 1020)));

            Assert.IsFalse(interval.Intersects(paramInterval));
            Assert.IsFalse(paramInterval.Intersects(interval));
        }

        
        [Test]
        public void Interval_Intersects_True_ImproperlyIntersection_TwoIntervalsEqual()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(Rand.GetRandomInt32(-5, -1));

            var end = now.AddMilliseconds(Rand.GetRandomInt32(1, 1000));

            var interval = new Interval<DateTime>(start, end);

            var paramInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        
        [Test]
        public void Interval_Intersects_True_ImproperlyIntersection_OneIntervalIncludesOrEqualsToAnother()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(Rand.GetRandomInt32(-10, -5));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(10, 1000));

            var paramStart = start.AddMilliseconds(Rand.GetRandomInt32(-4, 1));
            var paramEnd = end.AddMilliseconds(Rand.GetRandomInt32(0, 9));

            var interval = new Interval<DateTime>(start, end);
            var paramInterval = new Interval<DateTime>(paramStart, paramEnd);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        [Test]
        public void Interval_Intersects_True_ImproperlyIntersection_OneIntervalIncludedOrEqualsToAnother()
        {
            var now = DateTime.Now;

            var paramStart = now.AddMilliseconds(Rand.GetRandomInt32(-10, -5));
            var paramEnd = now.AddMilliseconds(Rand.GetRandomInt32(10, 1000));

            var start = paramStart.AddMilliseconds(Rand.GetRandomInt32(-4, 1));
            var end = paramEnd.AddMilliseconds(Rand.GetRandomInt32(0, 9));

            var interval = new Interval<DateTime>(start, end);
            var paramInterval = new Interval<DateTime>(paramStart, paramEnd);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        
        [Test]
        public void Interval_Intersects_True_ProperlyIntersection_FromLeftSide()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(-100, -20));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(0, 10));

            var paramStart = start.AddMilliseconds(Rand.GetRandomInt32(-10, 1));
            var paramEnd = start.AddMilliseconds(Rand.GetRandomInt32(0, 10));

            var interval = new Interval<DateTime>(start, end);
            var paramInterval = new Interval<DateTime>(paramStart, paramEnd);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        
        [Test]
        public void Interval_Intersects_ProperlyIntersection_FromRightSide_True()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(Rand.GetRandomInt32(-100, -20));
            var end = now.AddMilliseconds(Rand.GetRandomInt32(0, 10));

            var paramStart = end.AddMilliseconds(Rand.GetRandomInt32(-10, 1));
            var paramEnd = end.AddMilliseconds(Rand.GetRandomInt32(0, 10));

            var interval = new Interval<DateTime>(start, end);
            var paramInterval = new Interval<DateTime>(paramStart, paramEnd);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        
        [Test]
        public void Interval_Intersects_True_PointToPoint()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now, now);
            var paramInterval = new Interval<DateTime>(now, now);

            Assert.IsTrue(interval.Intersects(paramInterval));
        }

        
        [Test]
        public void Interval_Intersects_PointToPoint_False_FromLeftSide()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now, now);

            var paramPoint = now.AddMilliseconds(Rand.GetRandomInt32(-10, -1));

            var paramInterval = new Interval<DateTime>(paramPoint, paramPoint);

            Assert.IsFalse(interval.Intersects(paramInterval));
            Assert.IsFalse(paramInterval.Intersects(interval));
        }

        
        [Test]
        public void Interval_Intersects_PointToPoint_False_FromRightSide()
        {
            var now = DateTime.Now;

            var interval = new Interval<DateTime>(now, now);

            var paramPoint = now.AddMilliseconds(Rand.GetRandomInt32(1, 10));

            var paramInterval = new Interval<DateTime>(paramPoint, paramPoint);

            Assert.IsFalse(interval.Intersects(paramInterval));
            Assert.IsFalse(paramInterval.Intersects(interval));
        }

        [Test]
        public void Interval_Subtract_IncludedOrEquals()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            var interval = new Interval<DateTime>(start, end);
            
            var paramInterval = new Interval<DateTime>(start.AddMilliseconds(Rand.GetRandomInt32(-3, 1)),
                                                                      end.AddMilliseconds(Rand.GetRandomInt32(0, 5)));

            var subtracted = interval.Subtract(paramInterval);
            Assert.AreEqual(0, subtracted.Count);
        }


        [Test]
        public void Interval_Subtract_Equals()
        {
            var now = DateTime.Now;
            var start = now.AddDays(-10);
            var end = now.AddDays(10);

            var interval = new Interval<DateTime>(start, end);

            var subtracted = interval.Subtract(interval);
            Assert.AreEqual(0, subtracted.Count);
        }

        [Test]
        public void Interval_Subtract_IntersectsOnlyByOnePoint_StartPointOne_To_LeftPointAnother()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            var interval = new Interval<DateTime>(start, end);
            
            var paramInterval = new Interval<DateTime>(
                                                start.AddMilliseconds(Rand.GetRandomInt32(-10, -5)), 
                                                start);

            var subtracted = interval.Subtract(paramInterval);
            
            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(interval, subtracted[0]);
        }

        [Test]
        public void Interval_Subtract_DoesNotIntesect_LeftSide()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            var interval = new Interval<DateTime>(start, end);

            var paramInterval = new Interval<DateTime>(
                                    start.AddMilliseconds(Rand.GetRandomInt32(-10, -5)),
                                    start.AddMilliseconds(Rand.GetRandomInt32(-6, 1)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(interval, subtracted[0]);
        }

        [Test]
        public void Interval_Subtract_ProperlyIntersects_OneStartPointLessOrEqualThanAnotherStartPoint_OneEndPointIncludedAtInterval()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            var interval = new Interval<DateTime>(start, end);

            var paramInterval = new Interval<DateTime>(
                                    start.AddMilliseconds(Rand.GetRandomInt32(-10, 1)),
                                    start.AddMilliseconds(Rand.GetRandomInt32(1, 5)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(new Interval<DateTime>(paramInterval.End, interval.End), subtracted[0]);
        }

        [Test]
        public void Interval_Subtract_ProperlyIncludesNotZeroInterval()
        {
            var now = DateTime.Now;
            var start = now.AddDays(-10);
            var end = now.AddDays(10);

            var interval = new Interval<DateTime>(start, end);

            var paramInterval = new Interval<DateTime>(
                                    start.AddDays(Rand.GetRandomInt32(1, 5)),
                                    start.AddDays(Rand.GetRandomInt32(6, 10)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(2, subtracted.Count);
            Assert.AreEqual(new Interval<DateTime>(interval.Start, paramInterval.Start), subtracted[0]);
            Assert.AreEqual(new Interval<DateTime>(paramInterval.End, interval.End), subtracted[1]);
        }

        [Test]
        public void Interval_Subtract_ProperlyIncludesPoint_ReturnsSourceInterval()
        {
            var now = DateTime.Now;
            var start = now.AddDays(-10);
            var end = now.AddDays(10);

            var interval = new Interval<DateTime>(start, end);

            var point = start.AddDays(Rand.GetRandomInt32(1, 5));
            var paramInterval = new Interval<DateTime>(point, point);

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(interval, subtracted[0]);
        }


        [Test]
        public void Interval_Subtract_StartPointProperlyIncludes_EndPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            var interval = new Interval<DateTime>(start, end);

            var paramInterval = new Interval<DateTime>(
                                    start.AddMilliseconds(Rand.GetRandomInt32(1, 5)),
                                    end.AddMilliseconds(Rand.GetRandomInt32(0, 3)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(new Interval<DateTime>(interval.Start, paramInterval.Start), subtracted[0]);
        }
        
        [Test]
        public void Interval_Subtract_OneStartPointEqualsToEndPointOfAnother_OneEndPointGreaterThanAnotherEndPoint()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            var interval = new Interval<DateTime>(start, end);

            var paramInterval = new Interval<DateTime>(
                                    end.AddMilliseconds(Rand.GetRandomInt32(0, 3)),
                                    end.AddMilliseconds(Rand.GetRandomInt32(2, 5)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(interval, subtracted[0]);
        }

        public void Interval_IsPoint_True()
        {
            var now = DateTime.Now;
            var interval = new Interval<DateTime>(now, now);
            Assert.IsTrue(interval.IsPoint);
        }

        public void Interval_IsPoint_False()
        {
            var now = DateTime.Now;
            var interval = new Interval<DateTime>(now, now.AddDays(Rand.GetRandomInt32(1, 100)));
            Assert.IsFalse(interval.IsPoint);
        }

        public void Interval_Equals_True()
        {
            var now = DateTime.Now;
            var end = now.AddDays(Rand.GetRandomInt32(1, 100));
            
            var interval1 = new Interval<DateTime>(now, end);
            var interval2 = new Interval<DateTime>(now, end);
            
            Assert.IsTrue(interval1.Equals(interval2));
            Assert.IsTrue(interval2.Equals(interval1));
        }

        public void Interval_Equals_False_EndPointsDifferent()
        {
            var now = DateTime.Now;
            
            var end1 = now.AddDays(Rand.GetRandomInt32(1, 10));
            var end2 = now.AddDays(Rand.GetRandomInt32(11, 100));

            var interval1 = new Interval<DateTime>(now, end1);
            var interval2 = new Interval<DateTime>(now, end2);

            Assert.IsFalse(interval1.Equals(interval2));
        }

        public void Interval_Equals_False_StartPointsDifferent()
        {
            var now = DateTime.Now;
            
            var interval1 = new Interval<DateTime>(now.AddDays(-Rand.GetRandomInt32(1, 5)), now);
            var interval2 = new Interval<DateTime>(now.AddDays(-Rand.GetRandomInt32(6, 10)), now);
            
            Assert.IsFalse(interval1.Equals(interval2));
            Assert.IsFalse(interval2.Equals(interval1));
        }

        public void Interval_Equals_False_StartPointsAndEndPointsDifferent()
        {
            var now = DateTime.Now;

            var interval1 = new Interval<DateTime>(now.AddDays(-Rand.GetRandomInt32(1, 5)), now.AddDays(Rand.GetRandomInt32(1, 5)));
            var interval2 = new Interval<DateTime>(now.AddDays(-Rand.GetRandomInt32(6, 10)), now.AddDays(Rand.GetRandomInt32(6, 10)));

            Assert.IsFalse(interval1.Equals(interval2));
            Assert.IsFalse(interval2.Equals(interval1));
        }
    }
}
