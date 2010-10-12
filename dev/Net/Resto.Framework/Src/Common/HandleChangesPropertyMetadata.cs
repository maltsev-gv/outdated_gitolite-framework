using System;
using System.Collections.Generic;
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
            return Observable.FromEvent<DependencyPropertyChangedEventHandler, DpChangedEventArgs>(
                handler => (sender, args) => handler(sender, new DpChangedEventArgs(args)),
                handler => AddPropertyChanged(dp, type, handler),
                handler => RemovePropertyChanged(dp, type, handler));
        }

        public static void AddPropertyChanged(DependencyProperty dp, Type type, DependencyPropertyChangedEventHandler handler)
        {
            if (!Handlers.ContainsKey(dp))
                throw new ArgumentException(string.Format("DependencyProperty {0} have no owner type with HandleChangesPropertyMetadata metadata type", dp.Name), "dp");
            Handlers[dp].AddHandler(type, handler);
        }

        public static void RemovePropertyChanged(DependencyProperty dp, Type type, DependencyPropertyChangedEventHandler handler)
        {
            Handlers[dp].RemoveHandler(type, handler);
        }

        public static void AddPropertyChanged(DependencyProperty dp, DependencyObjectType type, DependencyPropertyChangedEventHandler handler)
        {
            AddPropertyChanged(dp, type.SystemType, handler);
        }

        public static void RemovePropertyChanged(DependencyProperty dp, DependencyObjectType type, DependencyPropertyChangedEventHandler handler)
        {
            RemovePropertyChanged(dp, type.SystemType, handler);
        }

        private sealed class EventHandlerSet
        {
            private static readonly HashSetMultiDictionary<DependencyObjectType, Type> TypeHierarchyCache = new HashSetMultiDictionary<DependencyObjectType, Type>();

            private readonly Dictionary<Type, List<DependencyPropertyChangedEventHandler>> Handlers = new Dictionary<Type, List<DependencyPropertyChangedEventHandler>>();

            public void AddHandler(Type type, DependencyPropertyChangedEventHandler handler)
            {
                List<DependencyPropertyChangedEventHandler> handlers;
                if (!Handlers.TryGetValue(type, out handlers))
                {
                    handlers = new List<DependencyPropertyChangedEventHandler>();
                    Handlers[type] = handlers;
                }
                handlers.Add(handler);
            }

            public void RemoveHandler(Type type, DependencyPropertyChangedEventHandler handler)
            {
                List<DependencyPropertyChangedEventHandler> handlers;
                if (!Handlers.TryGetValue(type, out handlers) || !handlers.Remove(handler))
                {
                    throw new InvalidOperationException("Cannot unsubscribe event handler that hadn't been subscribed");
                }
            }

            public IEnumerable<DependencyPropertyChangedEventHandler> GetHandlers(DependencyObjectType type)
            {
                if (!TypeHierarchyCache.ContainsKey(type))
                {
                    TypeHierarchyCache[type] = CreateInvocationList(type).ToList();
                }
                return TypeHierarchyCache[type].Where(t => Handlers.ContainsKey(t)).SelectMany(t => Handlers[t]).Where(h => h != null);
            }

            private static IEnumerable<Type> CreateInvocationList(DependencyObjectType type)
            {
                foreach (var i in type.SystemType.GetInterfaces())
                {
                    yield return i;
                }
                while (type != null)
                {
                    yield return type.SystemType;
                    type = type.BaseType;
                }
            }
        }
    }
}