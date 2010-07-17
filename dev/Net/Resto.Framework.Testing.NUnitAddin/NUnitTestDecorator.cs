using System;
using System.Collections.Generic;
using NUnit.Core;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.NUnitAddin
{
    internal class NUnitTestDecorator : NUnit.Core.TestDecorator
    {
        private readonly List<Action> BeforeSetUpActions = new List<Action>();
        private readonly List<Action> AfterSetUpActions = new List<Action>();
        private readonly List<Action> BeforeTearDownActions = new List<Action>();
        private readonly List<Action> AfterTearDownActions = new List<Action>();
        private readonly List<Action<TestResult>> OnExceptionActions = new List<Action<TestResult>>();

        private static readonly Func<TestMethod, object[]> GetArguments = ExpressionHelper.GetFieldGetter<TestMethod, object[]>("arguments");
        private static readonly Action<TestMethod, object[]> SetArguments = ExpressionHelper.GetFieldSetter<TestMethod, object[]>("arguments");

        public NUnitTestDecorator(TestMethod method)
            : base(method)
        {
            ExceptionProcessor = method.ExceptionProcessor;
            SetArguments(this, GetArguments(method));
        }

        public override void doRun(TestResult testResult)
        {
            BeforeSetUp();
            try
            {
                base.doRun(testResult);
            }
            finally
            {
                AfterTearDown();
            }
        }

        public override void RunTestMethod(TestResult testResult)
        {
            AfterSetUp();
            try
            {
                base.RunTestMethod(testResult);
            }
            finally
            {
                BeforeTearDown();
            }
        }

        protected override void RecordException(Exception exception, TestResult testResult)
        {
            base.RecordException(exception, testResult);
            OnException(testResult);
        }

        private void BeforeSetUp()
        {
            foreach (var action in BeforeSetUpActions)
            {
                action();
            }
        }

        private void AfterSetUp()
        {
            foreach (var action in AfterSetUpActions)
            {
                action();
            }
        }

        private void BeforeTearDown()
        {
            for (var i = BeforeTearDownActions.Count - 1; i >= 0; i--)
            {
                BeforeTearDownActions[i]();
            }
        }

        private void AfterTearDown()
        {
            for (var i = AfterTearDownActions.Count - 1; i >= 0; i--)
            {
                AfterTearDownActions[i]();
            }
        }

        private void OnException(TestResult testResult)
        {
            foreach (var action in OnExceptionActions)
            {
                try
                {
                    action(testResult);
                }
                catch(Exception ex)
                {
                    var tr = new TestResult(new TestName {FullName = action.ToString()});
                    tr.Error(ex, FailureSite.TearDown);
                    testResult.AddResult(tr);
                }
            }
        }

        public void AddBeforeSetUpAfterTearDown(Action beforeSetUp, Action afterTearDown)
        {
            BeforeSetUpActions.Add(beforeSetUp);
            AfterTearDownActions.Add(afterTearDown);
        }

        public void AddAfterSetUpBeforeTearDown(Action afterSetUp, Action beforeTearDown)
        {
            AfterSetUpActions.Add(afterSetUp);
            BeforeTearDownActions.Add(beforeTearDown);
        }

        public void AddOnException(Action<TestResult> onException)
        {
            OnExceptionActions.Add(onException);
        }
    }
}
