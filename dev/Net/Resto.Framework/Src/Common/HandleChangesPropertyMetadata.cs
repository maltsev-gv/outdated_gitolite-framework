using System;
using System.Collections.Generic;
using System.Disposables;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace Resto.Framework.Common
{
    public class HandleChangesPropertyMetadata : FrameworkPropertyMetadata
    {
        private static readonly Dictionary<DependencyProperty, EventHandlerSet> Handlers = new Dictionary<DependencyProperty, EventHandlerSet>();
        private DependencyObjectType ownerType;
        private HandleChangesPropertyMetadata rootMetadata;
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

            if (!Handlers.ContainsKey(dp))
                Handlers[dp] = new EventHandlerSet();

            ownerType = DependencyObjectType.FromSystemType(targetType);
            rootMetadata = GetRootMetadata(ownerType, dp);
            if (rootMetadata == null)
            {
                propertyChangedCallbackInternal = PropertyChangedCallback;
                PropertyChangedCallback = OnPropertyChanged;
            }
            base.OnApply(dp, targetType);
        }

        private static HandleChangesPropertyMetadata GetRootMetadata(DependencyObjectType type, DependencyProperty property)
        {
            do
            {
                type = type.BaseType;

                var pm = property.GetMetadata(type);
                if (pm == null)
                    return null;

                var hcpm = pm as HandleChangesPropertyMetadata;
                if (hcpm != null)
                    return hcpm.rootMetadata ?? hcpm;

            } while (type != null);
            return null;
        }

        private void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (propertyChangedCallbackInternal != null)
                propertyChangedCallbackInternal(d, e);

            var handlers = Handlers[e.Property].GetHandlers(d.DependencyObjectType).ToList();
            foreach (var handler in handlers)
                handler(d, e);
        }

        public static IObservable<IEvent<DpChangedEventArgs>> Observe(DependencyProperty dp, Type type)
        {
            return Observable.CreateWithDisposable<IEvent<DpChangedEventArgs>>(
                    observer => Handlers[dp].Subscribe(type, (o, e) => observer.OnNext(Event.Create(o, new DpChangedEventArgs(e)))));
        }

        public static IDisposable Subscribe(DependencyProperty dp, Type type, DependencyPropertyChangedEventHandler handler)
        {
            if (!Handlers.ContainsKey(dp))
                throw new ArgumentException(string.Format("DependencyProperty {0} have no owner type with HandleChangesPropertyMetadata metadata type", dp.Name), "dp");
            return Handlers[dp].Subscribe(type, handler);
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

            private class Data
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