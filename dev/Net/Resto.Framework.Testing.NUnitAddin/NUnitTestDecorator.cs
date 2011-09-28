using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using NUnit.Core;
using Resto.Framework.Common;

namespace Resto.Framework.Testing.NUnitAddin
{
    [DebuggerStepThrough]
    internal class NUnitTestDecorator : NUnitTestMethod
    {
        private readonly List<Action> beforeSetUpActions = new List<Action>();
        private readonly List<Action> afterSetUpActions = new List<Action>();
        private readonly List<Action<TestResult>> beforeTearDownActions = new List<Action<TestResult>>();
        private readonly List<Action<TestResult>> afterTearDownActions = new List<Action<TestResult>>();
        private readonly List<Action<TestResult>> onExceptionActions = new List<Action<TestResult>>();

        private static readonly Func<TestMethod, object[]> GetArguments = ExpressionHelper.GetFieldGetter<TestMethod, object[]>("arguments");
        private static readonly Action<TestMethod, object[]> SetArguments = ExpressionHelper.GetFieldSetter<TestMethod, object[]>("arguments");

        public NUnitTestDecorator(NUnitTestMethod method)
            : base(method.Method)
        {
            RunState = method.RunState;
            IgnoreReason = method.IgnoreReason;
            Description = method.Description;
            Categories = new ArrayList(method.Categories);
            ExceptionProcessor = method.ExceptionProcessor;
            Parent = method.Parent;

            if (method.Properties != null)
            {
                Properties = new ListDictionary();
                foreach (DictionaryEntry entry in method.Properties)
                {
                    Properties.Add(entry.Key, entry.Value);
                }
            }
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
                AfterTearDown(testResult);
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
                BeforeTearDown(testResult);
            }
        }

        protected override void RecordException(Exception exception, TestResult testResult, FailureSite failureSite)
        {
            base.RecordException(exception, testResult, failureSite);
            OnException(testResult);
        }

        private void BeforeSetUp()
        {
            foreach (var action in beforeSetUpActions)
            {
                action();
            }
        }

        private void AfterSetUp()
        {
            foreach (var action in afterSetUpActions)
            {
                action();
            }
        }

        private void BeforeTearDown(TestResult testResult)
        {
            for (var i = beforeTearDownActions.Count - 1; i >= 0; i--)
            {
                beforeTearDownActions[i](testResult);
            }
        }

        private void AfterTearDown(TestResult testResult)
        {
            for (var i = afterTearDownActions.Count - 1; i >= 0; i--)
            {
                afterTearDownActions[i](testResult);
            }
        }

        private void OnException(TestResult testResult)
        {
            foreach (var action in onExceptionActions)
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

        public void AddBeforeSetUpAfterTearDown(Action beforeSetUp, Action<TestResult> afterTearDown)
        {
            beforeSetUpActions.Add(beforeSetUp);
            afterTearDownActions.Add(afterTearDown);
        }

        public void AddAfterSetUpBeforeTearDown(Action afterSetUp, Action<TestResult> beforeTearDown)
        {
            afterSetUpActions.Add(afterSetUp);
            beforeTearDownActions.Add(beforeTearDown);
        }

        public void AddOnException(Action<TestResult> onException)
        {
            onExceptionActions.Add(onException);
        }
    }
}
