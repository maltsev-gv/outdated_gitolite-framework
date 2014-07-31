using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using JetBrains.Annotations;

namespace Resto.Framework.Common.StateMachine
{
    public abstract class StateMachine<TState, TEvent> : IDisposable
    {
        #region Private Fields

        private readonly Subject<TEvent> internalEventsSubject = new Subject<TEvent>();
        private readonly IDisposable subscription;
        #endregion

        #region Protected Fields

        protected readonly Object Gate = new Object();
        protected bool Disposed;

        #endregion

        #region Ctor

        protected StateMachine(TState initialState)
        {
            subscription = internalEventsSubject
                .Scan(initialState, ProcessEventAndGetNextState)
                .DistinctUntilChanged()
                .Subscribe(StateEntry);
        }

        #endregion

        #region Private Methods

        private TState ProcessEventAndGetNextState([NotNull] TState currentState, [NotNull] TEvent e)
        {
            var transitionItem = TransitionTable
                .FirstOrDefault(item => currentState.Equals(item.Key.First) && e.Equals(item.Key.Second));
            return transitionItem.Value == null ? currentState : transitionItem.Value(currentState, e);
        }

        #endregion

        #region Public Methods

        public void Dispose()
        {
            lock (Gate)
            {
                if (Disposed)
                    return;
                
                DisposeManaged();

                subscription.Dispose();
                internalEventsSubject.Dispose();

                Disposed = true;
            }
        }

        #endregion

        #region Protected Methods

        protected virtual void DisposeManaged()
        {
        }

        protected virtual void StateEntry(TState state)
        {
        }

        protected void Fire(TEvent e)
        {
            lock (Gate)
            {
                if (Disposed)
                    return;

                internalEventsSubject.OnNext(e);
            }
        }

        protected void CompleteSequence()
        {
            internalEventsSubject.OnCompleted();
        }

        #endregion

        #region Properties

        protected abstract Dictionary<Pair<TState, TEvent>, Func<TState, TEvent, TState>> TransitionTable { get; }

        #endregion
    }
}