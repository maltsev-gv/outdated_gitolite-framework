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
        private PropertyChangedCallback propertyChangedCallbackInternal;
        private DependencyObjectType doType;
        private readonly EventHandlerList handlers = new EventHandlerList();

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
            if (targetType != null)
            {
                doType = DependencyObjectType.FromSystemType(targetType);
                propertyChangedCallbackInternal = PropertyChangedCallback;
                PropertyChangedCallback = OnPropertyChanged;
            }
            base.OnApply(dp, targetType);
        }

        private void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (propertyChangedCallbackInternal != null)
                propertyChangedCallbackInternal(d, e);

            var handler = handlers[d.DependencyObjectType] as DependencyPropertyChangedEventHandler;
            if (handler != null)
                handler(d, e);
        }

        public static void AddPropertyChanged(DependencyProperty dp, DependencyObjectType type, DependencyPropertyChangedEventHandler handler)
        {
            var hcpm = dp.GetMetadata(type) as HandleChangesPropertyMetadata;
            if (hcpm == null)
                throw new ArgumentException();
            hcpm.AddPropertyChanged(type, handler);
        }

        public static void RemovePropertyChanged(DependencyProperty dp, DependencyObjectType type, DependencyPropertyChangedEventHandler handler)
        {
            var hcpm = dp.GetMetadata(type) as HandleChangesPropertyMetadata;
            if (hcpm == null)
                throw new ArgumentException();
            hcpm.RemovePropertyChanged(type, handler);
        }

        private void AddPropertyChanged(DependencyObjectType type, DependencyPropertyChangedEventHandler handler)
        {
            if (type != doType && !type.IsSubclassOf(doType))
                throw new ArgumentException();
            handlers.AddHandler(type, handler);
        }

        private void RemovePropertyChanged(DependencyObjectType type, DependencyPropertyChangedEventHandler handler)
        {
            if (type != doType && !type.IsSubclassOf(doType))
                throw new ArgumentException();
            handlers.RemoveHandler(type, handler);
        }
    }
}