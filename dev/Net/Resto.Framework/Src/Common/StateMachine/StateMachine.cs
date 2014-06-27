using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using JetBrains.Annotations;

namespace Resto.Framework.Common.StateMachine
{
    public abstract class StateMachine<TState, TEvent>
    {
        #region Private Fields

        private readonly Subject<TEvent> internalEventsSubject = new Subject<TEvent>();
        private readonly IObservable<TState> internalStatesObservable;
        private readonly Object gate = new Object();

        #endregion

        #region Ctor

        protected StateMachine(TState initialState)
        {
            var internalEventsObservable = internalEventsSubject.AsObservable();
            internalStatesObservable = internalEventsObservable
                .Scan(initialState, ProcessEventAndGetNextState)
                .DistinctUntilChanged()
                .Publish()
                .RefCount();
        }

        #endregion

        #region Private Methods

        private TState ProcessEventAndGetNextState([NotNull] TState currentState, [NotNull] TEvent e)
        {
            var transitionItem =
                TransitionTable
                    .FirstOrDefault(
                        item =>
                        item.Key.First == currentState.GetHashCode() && item.Key.Second == e.GetHashCode());
            return transitionItem.Value == null ? currentState : transitionItem.Value(currentState, e);
        }

        #endregion

        #region Public Methods

        protected IDisposable Subscribe(Action<TState> handler)
        {
            return internalStatesObservable.Subscribe(handler);
        }

        protected void Fire(TEvent e)
        {
            lock (gate)
            {
                internalEventsSubject.OnNext(e);
            }
        }

        #endregion

        #region Properties

        protected abstract Dictionary<Pair<int, int>, Func<TState, TEvent, TState>> TransitionTable { get; }

        #endregion
    }
}