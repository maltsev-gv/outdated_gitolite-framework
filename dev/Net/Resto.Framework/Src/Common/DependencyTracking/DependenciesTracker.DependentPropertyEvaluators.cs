using System;
using System.Windows;

namespace Resto.Framework.Common.DependencyTracking
{
    public sealed partial class DependenciesTracker<T> where T : DependencyObject
    {
        private sealed class DependentPropertyEvaluator
        {
            #region Inner Types
            private enum EvaluationFaultBehaviour
            {
                RaiseException,
                HideException,
                UseFallbackValue
            }
            #endregion

            #region Fields
            private readonly Func<T, object> evaluator;
            private readonly object fallbackValue;
            private readonly EvaluationFaultBehaviour behaviour;
            #endregion

            #region Ctors
            private DependentPropertyEvaluator(Func<T, object> evaluator, object fallbackValue,
                                               EvaluationFaultBehaviour behaviour)
            {
                this.evaluator = evaluator;
                this.fallbackValue = fallbackValue;
                this.behaviour = behaviour;
            }

            internal DependentPropertyEvaluator(Func<T, object> evaluator, object fallbackValue)
                : this(evaluator, fallbackValue, EvaluationFaultBehaviour.UseFallbackValue)
            {}

            internal DependentPropertyEvaluator(Func<T, object> evaluator, bool raiseException)
                : this(evaluator, null, raiseException ? EvaluationFaultBehaviour.RaiseException : EvaluationFaultBehaviour.HideException)
            {}
            #endregion

            #region Props
            internal void RecalculatePropertyValue(DependencyPropertyKey dependentProperty, T dependencyObject)
            {
                if (behaviour == EvaluationFaultBehaviour.RaiseException)
                {
                    dependencyObject.SetValue(dependentProperty, evaluator(dependencyObject));
                    return;
                }

                object newValue;
                try
                {
                    newValue = evaluator(dependencyObject);
                }
                catch (Exception)
                {
                    if (behaviour == EvaluationFaultBehaviour.UseFallbackValue)
                        dependencyObject.SetValue(dependentProperty, fallbackValue);

                    return;
                }

                dependencyObject.SetValue(dependentProperty, newValue);
            }
            #endregion
        }
    }
}
