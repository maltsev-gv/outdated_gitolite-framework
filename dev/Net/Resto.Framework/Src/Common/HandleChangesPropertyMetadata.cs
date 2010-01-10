using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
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
            : base() { }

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
                return;
            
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

            var handlers = Handlers[e.Property].GetHandlers(d.DependencyObjectType);
            foreach (var handler in handlers)
                handler(d, e);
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

        private class EventHandlerSet
        {
            private readonly Dictionary<Type, HandlerRef> Handlers = new Dictionary<Type, HandlerRef>();
            private readonly Dictionary<DependencyObjectType, IList<HandlerRef>> InvocationLists = new Dictionary<DependencyObjectType, IList<HandlerRef>>();

            public void AddHandler(Type type, DependencyPropertyChangedEventHandler handler)
            {
                if (Handlers.ContainsKey(type))
                    Handlers[type].Handler += handler;
                else
                    Handlers[type] = new HandlerRef(handler);
            }

            public void RemoveHandler(Type type, DependencyPropertyChangedEventHandler handler)
            {
                var handlerRef = Handlers[type];
                if (handlerRef != null)
                    handlerRef.Handler -= handler;
            }

            public IEnumerable<DependencyPropertyChangedEventHandler> GetHandlers(DependencyObjectType type)
            {
                if (!InvocationLists.ContainsKey(type))
                {
                    InvocationLists[type] = CreateInvocationList(type).ToList();
                }
                return InvocationLists[type].Select(hr => hr.Handler).Where(h => h != null);
            }

            private IEnumerable<HandlerRef> CreateInvocationList(DependencyObjectType type)
            {
                foreach (var i in type.SystemType.GetInterfaces())
                {
                    yield return GetHandlerRef(i);
                }
                while (type != null)
                {
                    yield return GetHandlerRef(type.SystemType);
                    type = type.BaseType;
                }
            }

            private HandlerRef GetHandlerRef(Type type)
            {
                if (!Handlers.ContainsKey(type))
                    Handlers.Add(type, new HandlerRef());
                return Handlers[type];
            }

            private sealed class HandlerRef
            {
                public DependencyPropertyChangedEventHandler Handler { get; set; }

                public HandlerRef()
                    : this(null)
                {
                }

                public HandlerRef(DependencyPropertyChangedEventHandler handler)
                {
                    Handler = handler;
                }
            }
        }

    }
}