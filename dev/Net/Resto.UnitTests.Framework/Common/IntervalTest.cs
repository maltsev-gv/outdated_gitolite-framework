using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Resto.Framework.Common;
using Resto.Framework.Testing;

namespace Resto.UnitTests.Framework.Common
{
    /// <summary>
    /// Summary description for IntervalTest
    /// </summary>
    [TestClass]
    public class IntervalTest
    {

        #region ctor tests

        
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Interval_Ctor_ArgumentException_StartGreaterThanEnd()
        {
            DateTime now = DateTime.Now;
            new Interval<DateTime>(now.AddDays(1), now);
        }
        
        
        [TestMethod]
        public void Interval_Ctor_Success()
        {
            DateTime now = DateTime.Now;

            var start = now;
            var end = now.AddDays(1);

            var interval = new Interval<DateTime>(start, end);
            Assert.AreEqual(start, interval.Start);
            Assert.AreEqual(end, interval.End);
        }

        
        [TestMethod]
        public void Interval_Ctor_CreateOnePointInterval_Success()
        {
            DateTime now = DateTime.Now;
            var interval = new Interval<DateTime>(now, now);
            Assert.AreEqual(now, interval.Start);
            Assert.AreEqual(now, interval.End);
        }

        #endregion

        #region IsIncluded(Interval) tests

        
        [TestMethod]
        public void Interval_IsIncluded_True_ProperlyIncluded()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(+12));
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Assert.IsTrue(testingInterval.IsIncluded(paramInterval));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_True_ImproperlyIncluded_TwoIntervalsEquals()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));
            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(start, end);
            Assert.IsTrue(testingInterval.IsIncluded(paramInterval));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_True_ProperlyIncluded_StartPointsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(start, end.AddMilliseconds(10));

            Assert.IsTrue(testingInterval.IsIncluded(paramInterval));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_True_ProperlyIncluded_EndPointsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(start.AddMilliseconds(-10), end);

            Assert.IsTrue(testingInterval.IsIncluded(paramInterval));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_False_ProperlyIncludes()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(+12));
            Assert.IsFalse(testingInterval.IsIncluded(paramInterval));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_False_ProperlyIntersects()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-25), now.AddMilliseconds(+23));
            Assert.IsFalse(testingInterval.IsIncluded(paramInterval));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_False_ProperlyIntersects_EndPointsEqual()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-25), now.AddMilliseconds(24));
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Assert.IsFalse(testingInterval.IsIncluded(paramInterval));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_False_ProperlyIntersects_StartPointsEqual()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> interval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(25));
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Assert.IsFalse(interval.IsIncluded(paramInterval));
        }

        #endregion

        #region IsIncluded(Point pt1, Point pt2) tests

        
        [TestMethod]
        public void Interval_Point_IsIncluded_True_ProperlyIncluded()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(12));

            var start = now.AddMilliseconds(-24);
            var end = now.AddMilliseconds(24);

            Assert.IsTrue(testingInterval.IsIncluded(start, end));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_Point_True_ImproperlyIncluded_TwoIntervalsEquals()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(testingInterval.IsIncluded(start, end));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_Point_True_ProperlyIncluded_StartPointsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end);

            var paramEnd = end.AddMilliseconds(10);

            Assert.IsTrue(testingInterval.IsIncluded(start, paramEnd));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_Point_True_ProperlyIncluded_EndPointsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end);

            var paramStart = start.AddMilliseconds(-10);

            Assert.IsTrue(testingInterval.IsIncluded(paramStart, end));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_Point_False_ProperlyIncludes()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            var start = now.AddMilliseconds(-12);
            var end = now.AddMilliseconds(+12);

            Assert.IsFalse(testingInterval.IsIncluded(start, end));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_Point_False_ProperlyIntersects()
        {
            DateTime now = DateTime.Now;

            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            var start = now.AddMilliseconds(-25);
            var end = now.AddMilliseconds(+23);


            Assert.IsFalse(testingInterval.IsIncluded(start, end));
        }

        
        [TestMethod]
        public void Interval_IsIncluded_Point_False_ProperlyIntersects_EndPointsEqual()
        {
            DateTime now = DateTime.Now;

            var end = now.AddMilliseconds(24);

            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-25), end);

            var paramStart = now.AddMilliseconds(-24);

            Assert.IsFalse(testingInterval.IsIncluded(paramStart, end));
        }

        [TestMethod]
        public void Interval_IsIncluded_Point_False_ProperlyIntersects_StartPointsEqual()
        {
            DateTime now = DateTime.Now;

            var start = now.AddMilliseconds(-24);

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, now.AddMilliseconds(25));

            var paramEnd = now.AddMilliseconds(24);

            Assert.IsFalse(testingInterval.IsIncluded(start, paramEnd));
        }

        #endregion

        #region Includes(Interval) tests

        
        [TestMethod]
        public void Interval_Includes_True_ProperlyIncludes()
        {
            DateTime now = DateTime.Now;

            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(12));

            Assert.IsTrue(testingInterval.Includes(paramInterval));
        }

        
        [TestMethod]
        public void Interval_Includes_True_ImproperlyIncludes_TwoIntervalsEquals()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));
            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(start, end);
            Assert.IsTrue(testingInterval.Includes(paramInterval));
        }

        
        [TestMethod]
        public void Interval_Includes_True_ProperlyIncludes_StartPointsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end.AddMilliseconds(10));
            Interval<DateTime> paramInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(testingInterval.Includes(paramInterval));
        }

        
        [TestMethod]
        public void Interval_Includes_True_ProperlyIncludes_EndPointsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start.AddMilliseconds(-10), end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(testingInterval.Includes(paramInterval));
        }

        
        [TestMethod]
        public void Interval_Includes_False_ProperlyIncluded()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(+12));
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            Assert.IsFalse(testingInterval.Includes(paramInterval));
        }

        
        [TestMethod]
        public void Interval_Includes_False_ProperlyIntersects()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-25), now.AddMilliseconds(23));
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            Assert.IsFalse(testingInterval.Includes(paramInterval));
        }

        
        [TestMethod]
        public void Interval_Includes_False_ProperlyIntersects_EndPointsEqual()
        {
            DateTime now = DateTime.Now;
            var end = now.AddMilliseconds(24);

            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(-25), end);

            Assert.IsFalse(testingInterval.Includes(paramInterval));
        }

        
        [TestMethod]
        public void Interval_Includes_False_ProperlyIntersects_StartPointsEqual()
        {
            DateTime now = DateTime.Now;
            var start = now.AddMilliseconds(-24);
            Interval<DateTime> testingInterval = new Interval<DateTime>(start, now.AddMilliseconds(24));
            Interval<DateTime> paramInterval = new Interval<DateTime>(start, now.AddMilliseconds(25));

            Assert.IsFalse(testingInterval.Includes(paramInterval));
        }

        #endregion

        #region Includes(Point start, Point end) tests

        
        [TestMethod]
        public void Interval_Includes_Point_True_ProperlyIncludes()
        {
            DateTime now = DateTime.Now;

            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-24), now.AddMilliseconds(24));

            var start = now.AddMilliseconds(-12);
            var end = now.AddMilliseconds(+12);

            Assert.IsTrue(testingInterval.Includes(start, end));
        }

        
        [TestMethod]
        public void Interval_Includes_Point_True_ImproperlyIncludes_TwoIntervalsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(testingInterval.Includes(start, end));
        }

        
        [TestMethod]
        public void Interval_Includes_Point_True_ProperlyIncludes_StartPointsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start, end.AddMilliseconds(10));

            Assert.IsTrue(testingInterval.Includes(start, end));
        }

        
        [TestMethod]
        public void Interval_Includes_Point_True_ProperlyIncludes_EndPointsEqual()
        {
            DateTime now = DateTime.Now;
            DateTime start = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 50));
            DateTime end = now.AddMilliseconds(Randomizer.GetRandomInt32(51, 100));

            Interval<DateTime> testingInterval = new Interval<DateTime>(start.AddMilliseconds(-10), end);

            Assert.IsTrue(testingInterval.Includes(start, end));
        }

        
        [TestMethod]
        public void Interval_Includes_Point_False_ProperlyIncluded()
        {
            DateTime now = DateTime.Now;
            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-12), now.AddMilliseconds(+12));

            var start = now.AddMilliseconds(-24);
            var end = now.AddMilliseconds(24);

            Assert.IsFalse(testingInterval.Includes(start, end));
        }

        
        [TestMethod]
        public void Interval_Includes_Point_False_ProperlyIntersects()
        {
            DateTime now = DateTime.Now;

            Interval<DateTime> testingInterval = new Interval<DateTime>(now.AddMilliseconds(-25), now.AddMilliseconds(+23));

            var start = now.AddMilliseconds(-24);
            var end = now.AddMilliseconds(24);

            Assert.IsFalse(testingInterval.Includes(start, end));
        }

        
        [TestMethod]
        public void Interval_Includes_Point_False_ProperlyIntersects_EndPointsEqual()
        {
            DateTime now = DateTime.Now;

            var end = now.AddMilliseconds(24);

            Interval<DateTime> interval = new Interval<DateTime>(now.AddMilliseconds(-24), end);

            var start = now.AddMilliseconds(-25);

            Assert.IsFalse(interval.Includes(start, end));
        }

        
        [TestMethod]
        public void Interval_Includes_Point_False_ProperlyIntersects_StartPointsEqual()
        {
            DateTime now = DateTime.Now;
            var start = now.AddMilliseconds(-24);

            Interval<DateTime> interval = new Interval<DateTime>(start, now.AddMilliseconds(24));
            var paramEnd = now.AddMilliseconds(25);

            Assert.IsFalse(interval.Includes(start, paramEnd));
        }

        #endregion

        #region Includes(Point pt)

        
        [TestMethod]
        public void Interval_IntervalIncludesInnerPoint_True()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now.AddMilliseconds(-Randomizer.GetRandomInt32(6, 10)),
                                                                 now.AddMilliseconds(Randomizer.GetRandomInt32(6, 10)));

            var point = now.AddMilliseconds(Randomizer.GetRandomInt32(-5, 5));

            Assert.IsTrue(interval.Includes(point));
        }

        
        [TestMethod]
        public void Interval_IntervalIncludesOwnStartPoint_True()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(-Randomizer.GetRandomInt32(1, 10));
            Interval<DateTime> interval = new Interval<DateTime>(start,
                                                                 now.AddMilliseconds(Randomizer.GetRandomInt32(1, 10)));

            Assert.IsTrue(interval.Includes(start));
        }

        
        [TestMethod]
        public void Interval_IntervalIncludesOwnEndPoint_True()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(-Randomizer.GetRandomInt32(1, 10));
            var end = now.AddMilliseconds(Randomizer.GetRandomInt32(1, 10));
            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            Assert.IsTrue(interval.Includes(end));
        }

        
        [TestMethod]
        public void Interval_PointIncludesPoint_True()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now, now);

            Assert.IsTrue(interval.Includes(now));
        }

        [TestMethod]
        public void Interval_IntervalIncludesPoint_PointAtLeftSideOfInterval_False()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now.AddMilliseconds(-Randomizer.GetRandomInt32(1, 10)),
                                                                 now.AddMilliseconds(Randomizer.GetRandomInt32(1, 10)));

            var point = now.AddMilliseconds(-Randomizer.GetRandomInt32(11, 20));

            Assert.IsFalse(interval.Includes(point));
        }

        
        [TestMethod]
        public void Interval_IntervalIncludesPoint_PointAtRightSideOfInterval_False()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now.AddMilliseconds(-Randomizer.GetRandomInt32(1, 10)),
                                                                 now.AddMilliseconds(Randomizer.GetRandomInt32(1, 10)));

            var point = now.AddMilliseconds(Randomizer.GetRandomInt32(11, 20));

            Assert.IsFalse(interval.Includes(point));
        }

        
        [TestMethod]
        public void Interval_PointIncludesPoint_PointAtLeftSideOfInterval_False()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now, now);

            var point = now.AddMilliseconds(-Randomizer.GetRandomInt32(1, 20));

            Assert.IsFalse(interval.Includes(point));
        }

        
        [TestMethod]
        public void Interval_PointIncludesPoint_PointAtRightSideOfInterval_False()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now, now);

            var point = now.AddMilliseconds(Randomizer.GetRandomInt32(1, 20));

            Assert.IsFalse(interval.Includes(point));
        }

        #endregion

        
        [TestMethod]
        public void Interval_Intersects_False_IntervalAtLeftSide()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now.AddMilliseconds(Randomizer.GetRandomInt32(-5, -1)),
                                                                 now.AddMilliseconds(Randomizer.GetRandomInt32(1, 1000)));

            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(Randomizer.GetRandomInt32(-20, -10)),
                                                                      now.AddMilliseconds(Randomizer.GetRandomInt32(-10, -6)));

            Assert.IsFalse(interval.Intersects(paramInterval));
            Assert.IsFalse(paramInterval.Intersects(interval));
        }

        
        [TestMethod]
        public void Interval_Intersects_False_IntervalAtRightSide()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now.AddMilliseconds(Randomizer.GetRandomInt32(-5, -1)),
                                                                 now.AddMilliseconds(Randomizer.GetRandomInt32(1, 1000)));

            Interval<DateTime> paramInterval = new Interval<DateTime>(now.AddMilliseconds(Randomizer.GetRandomInt32(1001, 1010)),
                                                                      now.AddMilliseconds(Randomizer.GetRandomInt32(1010, 1020)));

            Assert.IsFalse(interval.Intersects(paramInterval));
            Assert.IsFalse(paramInterval.Intersects(interval));
        }

        
        [TestMethod]
        public void Interval_Intersects_True_ImproperlyIntersection_TwoIntervalsEqual()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(Randomizer.GetRandomInt32(-5, -1));

            var end = now.AddMilliseconds(Randomizer.GetRandomInt32(1, 1000));

            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            Interval<DateTime> paramInterval = new Interval<DateTime>(start, end);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        
        [TestMethod]
        public void Interval_Intersects_True_ImproperlyIntersection_OneIntervalIncludesOrEqualsToAnother()
        {
            var now = DateTime.Now;

            var start = now.AddMilliseconds(Randomizer.GetRandomInt32(-10, -5));
            var end = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 1000));

            var paramStart = start.AddMilliseconds(Randomizer.GetRandomInt32(-4, 1));
            var paramEnd = end.AddMilliseconds(Randomizer.GetRandomInt32(0, 9));

            Interval<DateTime> interval = new Interval<DateTime>(start, end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(paramStart, paramEnd);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        [TestMethod]
        public void Interval_Intersects_True_ImproperlyIntersection_OneIntervalIncludedOrEqualsToAnother()
        {
            var now = DateTime.Now;

            var paramStart = now.AddMilliseconds(Randomizer.GetRandomInt32(-10, -5));
            var paramEnd = now.AddMilliseconds(Randomizer.GetRandomInt32(10, 1000));

            var start = paramStart.AddMilliseconds(Randomizer.GetRandomInt32(-4, 1));
            var end = paramEnd.AddMilliseconds(Randomizer.GetRandomInt32(0, 9));

            Interval<DateTime> interval = new Interval<DateTime>(start, end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(paramStart, paramEnd);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        
        [TestMethod]
        public void Interval_Intersects_True_ProperlyIntersection_FromLeftSide()
        {
            DateTime now = DateTime.Now;
            var start = now.AddMilliseconds(Randomizer.GetRandomInt32(-100, -20));
            var end = now.AddMilliseconds(Randomizer.GetRandomInt32(0, 10));

            var paramStart = start.AddMilliseconds(Randomizer.GetRandomInt32(-10, 1));
            var paramEnd = start.AddMilliseconds(Randomizer.GetRandomInt32(0, 10));

            Interval<DateTime> interval = new Interval<DateTime>(start, end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(paramStart, paramEnd);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        
        [TestMethod]
        public void Interval_Intersects_ProperlyIntersection_FromRightSide_True()
        {
            DateTime now = DateTime.Now;
            var start = now.AddMilliseconds(Randomizer.GetRandomInt32(-100, -20));
            var end = now.AddMilliseconds(Randomizer.GetRandomInt32(0, 10));

            var paramStart = end.AddMilliseconds(Randomizer.GetRandomInt32(-10, 1));
            var paramEnd = end.AddMilliseconds(Randomizer.GetRandomInt32(0, 10));

            Interval<DateTime> interval = new Interval<DateTime>(start, end);
            Interval<DateTime> paramInterval = new Interval<DateTime>(paramStart, paramEnd);

            Assert.IsTrue(interval.Intersects(paramInterval));
            Assert.IsTrue(paramInterval.Intersects(interval));
        }

        
        [TestMethod]
        public void Interval_Intersects_True_PointToPoint()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now, now);
            Interval<DateTime> paramInterval = new Interval<DateTime>(now, now);

            Assert.IsTrue(interval.Intersects(paramInterval));
        }

        
        [TestMethod]
        public void Interval_Intersects_PointToPoint_False_FromLeftSide()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now, now);

            var paramPoint = now.AddMilliseconds(Randomizer.GetRandomInt32(-10, -1));

            Interval<DateTime> paramInterval = new Interval<DateTime>(paramPoint, paramPoint);

            Assert.IsFalse(interval.Intersects(paramInterval));
            Assert.IsFalse(paramInterval.Intersects(interval));
        }

        
        [TestMethod]
        public void Interval_Intersects_PointToPoint_False_FromRightSide()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval = new Interval<DateTime>(now, now);

            var paramPoint = now.AddMilliseconds(Randomizer.GetRandomInt32(1, 10));

            Interval<DateTime> paramInterval = new Interval<DateTime>(paramPoint, paramPoint);

            Assert.IsFalse(interval.Intersects(paramInterval));
            Assert.IsFalse(paramInterval.Intersects(interval));
        }

        [TestMethod]
        public void Interval_Subtract_IncludedOrEquals()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);
            
            Interval<DateTime> paramInterval = new Interval<DateTime>(start.AddMilliseconds(Randomizer.GetRandomInt32(-3, 1)),
                                                                      end.AddMilliseconds(Randomizer.GetRandomInt32(0, 5)));

            var subtracted = interval.Subtract(paramInterval);
            Assert.AreEqual(0, subtracted.Count);
        }


        [TestMethod]
        public void Interval_Subtract_Equals()
        {
            var now = DateTime.Now;
            var start = now.AddDays(-10);
            var end = now.AddDays(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            var subtracted = interval.Subtract(interval);
            Assert.AreEqual(0, subtracted.Count);
        }

        [TestMethod]
        public void Interval_Subtract_IntersectsOnlyByOnePoint_StartPointOne_To_LeftPointAnother()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);
            
            Interval<DateTime> paramInterval = new Interval<DateTime>(
                                                start.AddMilliseconds(Randomizer.GetRandomInt32(-10, -5)), 
                                                start);

            var subtracted = interval.Subtract(paramInterval);
            
            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(interval, subtracted[0]);
        }

        [TestMethod]
        public void Interval_Subtract_DoesNotIntesect_LeftSide()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            Interval<DateTime> paramInterval = new Interval<DateTime>(
                                    start.AddMilliseconds(Randomizer.GetRandomInt32(-10, -5)),
                                    start.AddMilliseconds(Randomizer.GetRandomInt32(-6, 1)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(interval, subtracted[0]);
        }

        [TestMethod]
        public void Interval_Subtract_ProperlyIntersects_OneStartPointLessOrEqualThanAnotherStartPoint_OneEndPointIncludedAtInterval()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            Interval<DateTime> paramInterval = new Interval<DateTime>(
                                    start.AddMilliseconds(Randomizer.GetRandomInt32(-10, 1)),
                                    start.AddMilliseconds(Randomizer.GetRandomInt32(1, 5)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(new Interval<DateTime>(paramInterval.End, interval.End), subtracted[0]);
        }

        [TestMethod]
        public void Interval_Subtract_ProperlyIncludesNotZeroInterval()
        {
            var now = DateTime.Now;
            var start = now.AddDays(-10);
            var end = now.AddDays(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            Interval<DateTime> paramInterval = new Interval<DateTime>(
                                    start.AddDays(Randomizer.GetRandomInt32(1, 5)),
                                    start.AddDays(Randomizer.GetRandomInt32(6, 10)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(2, subtracted.Count);
            Assert.AreEqual(new Interval<DateTime>(interval.Start, paramInterval.Start), subtracted[0]);
            Assert.AreEqual(new Interval<DateTime>(paramInterval.End, interval.End), subtracted[1]);
        }

        [TestMethod]
        public void Interval_Subtract_ProperlyIncludesPoint_ReturnsSourceInterval()
        {
            var now = DateTime.Now;
            var start = now.AddDays(-10);
            var end = now.AddDays(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            var point = start.AddDays(Randomizer.GetRandomInt32(1, 5));
            Interval<DateTime> paramInterval = new Interval<DateTime>(point, point);

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(interval, subtracted[0]);
        }


        [TestMethod]
        public void Interval_Subtract_StartPointProperlyIncludes_EndPointsEqual()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            Interval<DateTime> paramInterval = new Interval<DateTime>(
                                    start.AddMilliseconds(Randomizer.GetRandomInt32(1, 5)),
                                    end.AddMilliseconds(Randomizer.GetRandomInt32(0, 3)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(new Interval<DateTime>(interval.Start, paramInterval.Start), subtracted[0]);
        }
        
        [TestMethod]
        public void Interval_Subtract_OneStartPointEqualsToEndPointOfAnother_OneEndPointGreaterThanAnotherEndPoint()
        {
            var now = DateTime.Now;
            var start = now.AddMilliseconds(-10);
            var end = now.AddMilliseconds(10);

            Interval<DateTime> interval = new Interval<DateTime>(start, end);

            Interval<DateTime> paramInterval = new Interval<DateTime>(
                                    end.AddMilliseconds(Randomizer.GetRandomInt32(0, 3)),
                                    end.AddMilliseconds(Randomizer.GetRandomInt32(2, 5)));

            var subtracted = interval.Subtract(paramInterval);

            Assert.AreEqual(1, subtracted.Count);
            Assert.AreEqual(interval, subtracted[0]);
        }

        public void Interval_IsPoint_True()
        {
            var now = DateTime.Now;
            Interval<DateTime> interval = new Interval<DateTime>(now, now);
            Assert.IsTrue(interval.IsPoint);
        }

        public void Interval_IsPoint_False()
        {
            var now = DateTime.Now;
            Interval<DateTime> interval = new Interval<DateTime>(now, now.AddDays(Randomizer.GetRandomInt32(1, 100)));
            Assert.IsFalse(interval.IsPoint);
        }

        public void Interval_Equals_True()
        {
            var now = DateTime.Now;
            var end = now.AddDays(Randomizer.GetRandomInt32(1, 100));
            
            Interval<DateTime> interval1 = new Interval<DateTime>(now, end);
            Interval<DateTime> interval2 = new Interval<DateTime>(now, end);
            
            Assert.IsTrue(interval1.Equals(interval2));
            Assert.IsTrue(interval2.Equals(interval1));
        }

        public void Interval_Equals_False_EndPointsDifferent()
        {
            var now = DateTime.Now;
            
            var end1 = now.AddDays(Randomizer.GetRandomInt32(1, 10));
            var end2 = now.AddDays(Randomizer.GetRandomInt32(11, 100));

            Interval<DateTime> interval1 = new Interval<DateTime>(now, end1);
            Interval<DateTime> interval2 = new Interval<DateTime>(now, end2);

            Assert.IsFalse(interval1.Equals(interval2));
        }

        public void Interval_Equals_False_StartPointsDifferent()
        {
            var now = DateTime.Now;
            
            Interval<DateTime> interval1 = new Interval<DateTime>(now.AddDays(-Randomizer.GetRandomInt32(1, 5)), now);
            Interval<DateTime> interval2 = new Interval<DateTime>(now.AddDays(-Randomizer.GetRandomInt32(6, 10)), now);
            
            Assert.IsFalse(interval1.Equals(interval2));
            Assert.IsFalse(interval2.Equals(interval1));
        }

        public void Interval_Equals_False_StartPointsAndEndPointsDifferent()
        {
            var now = DateTime.Now;

            Interval<DateTime> interval1 = new Interval<DateTime>(now.AddDays(-Randomizer.GetRandomInt32(1, 5)), now.AddDays(Randomizer.GetRandomInt32(1, 5)));
            Interval<DateTime> interval2 = new Interval<DateTime>(now.AddDays(-Randomizer.GetRandomInt32(6, 10)), now.AddDays(Randomizer.GetRandomInt32(6, 10)));

            Assert.IsFalse(interval1.Equals(interval2));
            Assert.IsFalse(interval2.Equals(interval1));
        }
    }
}
