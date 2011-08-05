using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.Common
{
    public class HandleChangesPropertyMetadata : FrameworkPropertyMetadata
    {
        private static readonly Dictionary<DependencyProperty, EventHandlerSet> AllPropertiesHandlers = new Dictionary<DependencyProperty, EventHandlerSet>();
        private EventHandlerSet propertyHandlers;
        private PropertyChangedCallback propertyChangedCallbackInternal;

        public HandleChangesPropertyMetadata()
        { }

        public HandleChangesPropertyMetadata(object defaultValue)
            : base(defaultValue) { }

        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags) 
            : base(defaultValue, flags) { }

        public HandleChangesPropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback)
            : base(defaultValue, propertyChangedCallback) { }

        public HandleChangesPropertyMetadata(PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(propertyChangedCallback, coerceValueCallback) { }

        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback)
            : base(defaultValue, flags, propertyChangedCallback) { }

        public HandleChangesPropertyMetadata(CoerceValueCallback coerceValueCallback)
            : base(null, coerceValueCallback) { }

        public HandleChangesPropertyMetadata(PropertyChangedCallback propertyChangedCallback)
            : base(propertyChangedCallback) { }
        
        public HandleChangesPropertyMetadata(object defaultValue, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(defaultValue, propertyChangedCallback, coerceValueCallback) { }

        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback) { }

        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback, bool isAnimationProhibited)
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback, isAnimationProhibited) { }

        public HandleChangesPropertyMetadata(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback, bool isAnimationProhibited, UpdateSourceTrigger defaultUpdateSourceTrigger) 
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback, isAnimationProhibited, defaultUpdateSourceTrigger) { }


        protected override void OnApply(DependencyProperty dp, Type targetType)
        {
            if (targetType == null)
            {
                base.OnApply(dp, targetType);
                return;
            }

            if (!AllPropertiesHandlers.TryGetValue(dp, out propertyHandlers))
            {
                propertyHandlers = new EventHandlerSet();
                propertyChangedCallbackInternal = PropertyChangedCallback;
                PropertyChangedCallback = OnPropertyChanged;
                AllPropertiesHandlers[dp] = propertyHandlers;
            }
            base.OnApply(dp, targetType);
        }

        private void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            OnPropertyChangedOverride(d, e);
            
            if (propertyChangedCallbackInternal != null)
                propertyChangedCallbackInternal(d, e);

            foreach (var handler in propertyHandlers.GetHandlers(d.DependencyObjectType).ToList())
                handler(d, e);
        }

        protected virtual void OnPropertyChangedOverride(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
        {
        }

        public static IObservable<EventPattern<DpChangedEventArgs>> Observe(DependencyProperty dp, Type type)
        {
            EventHandlerSet ehs;
            if (!AllPropertiesHandlers.TryGetValue(dp, out ehs))
                throw new ArgumentException(string.Format("DependencyProperty {0} has no owner type with HandleChangesPropertyMetadata metadata type", dp.Name), "dp");
            return ehs.Observe(type);
        }

        public static IDisposable Subscribe(DependencyProperty dp, Type type, DependencyPropertyChangedEventHandler handler)
        {
            EventHandlerSet ehs;
            if (!AllPropertiesHandlers.TryGetValue(dp, out ehs))
                throw new ArgumentException(string.Format("DependencyProperty {0} has no owner type with HandleChangesPropertyMetadata metadata type", dp.Name), "dp");
            return ehs.Subscribe(type, handler);
        }

        public static IDisposable Subscribe(DependencyProperty dp, DependencyObjectType type, DependencyPropertyChangedEventHandler handler)
        {
            return Subscribe(dp, type.SystemType, handler);
        }

        private sealed class EventHandlerSet
        {
            private readonly Cache<Type, Data> handlersCache;

            public EventHandlerSet()
            {
                handlersCache = new Cache<Type, Data>(HandlersCacheEvaluator);
            }

            public IObservable<EventPattern<DpChangedEventArgs>> Observe(Type type)
            {
                return Observable.Create<EventPattern<DpChangedEventArgs>>(
                    observer => Subscribe(type, (o, e) => observer.OnNext(new EventPattern<DpChangedEventArgs>(o, new DpChangedEventArgs(e)))));
            }

            public IDisposable Subscribe(Type type, DependencyPropertyChangedEventHandler handler)
            {
                var handlers = handlersCache[type].TypeHandlers;
                var node = handlers.AddLast(handler);
                return Disposable.Create(() => handlers.Remove(node));
            }

            public IEnumerable<DependencyPropertyChangedEventHandler> GetHandlers(DependencyObjectType type)
            {
                var tw = handlersCache[type.SystemType];
                return tw.TypeHandlers.Concat(tw.TypeHierarchy.SelectMany(t => t.TypeHandlers));
            }

            private Data HandlersCacheEvaluator(Type type)
            {
                return type.IsInterface
                    ? new Data(new Data[]{})
                    : new Data(GetHierarchy(type).Select(t => handlersCache[t]).ToArray());
            }

            private static IEnumerable<Type> GetHierarchy(Type type)
            {
                foreach (var i in type.GetInterfaces())
                    yield return i;

                type = type.BaseType;
                while (type != null)
                {
                    yield return type;
                    type = type.BaseType;
                }
            }

            private sealed class Data
            {
                public readonly Data[] TypeHierarchy;
                public readonly LinkedList<DependencyPropertyChangedEventHandler> TypeHandlers = new LinkedList<DependencyPropertyChangedEventHandler>();

                public Data(Data[] data)
                {
                    TypeHierarchy = data;
                }               
            }
        }
    }
}