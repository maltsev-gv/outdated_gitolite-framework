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
        private readonly IObservable<TState> internalStatesObservable;
        private readonly Object gate = new Object();
        private bool disposed;

        #endregion

        #region Ctor

        protected StateMachine(TState initialState)
        {
            var internalEventsObservable = internalEventsSubject.AsObservable();
            internalStatesObservable = internalEventsObservable
                .Scan(initialState, ProcessEventAndGetNextState)
                .DistinctUntilChanged()
                .Do(StateEntry)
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
        
        public void Dispose()
        {
            lock (gate)
            {
                if (disposed)
                    return;
                DisposeManaged();
                disposed = true;
            }

        }
        protected IDisposable Subscribe(Action<TState> handler)
        {
            return internalStatesObservable.Subscribe(handler);
        }

        protected void Fire(TEvent e)
        {
            lock (gate)
            {
                if (disposed)
                    return;
                internalEventsSubject.OnNext(e);
            }
        }

        #endregion

        #region Protected Methods
        /// <summary>
        /// Метод вызывается при переходе в новое состояние
        /// </summary>
        /// <param name="newState">Новое состояние</param>
        protected virtual void StateEntry(TState newState)
        {

        }

        /// <summary>
        /// Метод вызывается перед выходом из состояния
        /// </summary>
        /// <param name="oldState">Старое состояние</param>
        protected virtual void StateLeave(TState oldState)
        {

        }

        protected virtual void DisposeManaged()
        {
            internalEventsSubject.Dispose();
        }
        #endregion

        #region Properties

        protected abstract Dictionary<Pair<int, int>, Func<TState, TEvent, TState>> TransitionTable { get; }

        #endregion
    }
}