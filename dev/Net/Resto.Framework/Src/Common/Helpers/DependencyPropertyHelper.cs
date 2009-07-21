using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;

namespace Resto.Framework.Common
{
    public static class DependencyPropertyHelper
    {
        public static void AddValueChanged(this DependencyProperty dp, DependencyObject obj, EventHandler handler)
        {
            DependencyPropertyDescriptor.FromProperty(dp, dp.OwnerType).AddValueChanged(obj, handler);
        }

        public static void RemoveValueChanged(this DependencyProperty dp, DependencyObject obj, EventHandler handler)
        {
            DependencyPropertyDescriptor.FromProperty(dp, dp.OwnerType).RemoveValueChanged(obj, handler);
        }

        public static void SubscribeToNewUnsubscribeFromOldHandlers<T>(
                DependencyPropertyChangedEventArgs args, NotifyCollectionChangedEventHandler handler,
                params Func<T, INotifyCollectionChanged>[] props)
        {
            if (args.OldValue != null)
                props.ForEach(prop => prop((T)args.OldValue).CollectionChanged -= handler);
            if (args.NewValue != null)
                props.ForEach(prop => prop((T)args.NewValue).CollectionChanged += handler);
        }
    }
}
