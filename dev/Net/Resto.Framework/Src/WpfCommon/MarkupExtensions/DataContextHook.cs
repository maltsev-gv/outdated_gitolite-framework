using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media.Animation;

namespace Resto.Framework.WpfCommon.MarkupExtensions
{
    public class DataContextHook : Animatable
    {
        public static readonly DependencyProperty DataContextProperty =
            FrameworkElement.DataContextProperty.AddOwner(typeof(DataContextHook),
                new PropertyMetadata(null, OnDataContextChanged, OnDataContextCoerce));

        public static readonly DependencyProperty HookForProperty =
            DependencyProperty.Register("HookFor", typeof(DataContextHook), typeof(DataContextHook),
                new PropertyMetadata(null, OnHookForChanged));

        public DataContextHook()
        {
            BindingOperations.SetBinding(this, DataContextProperty, new Binding{ Mode = BindingMode.OneWay });
            IsSynchronizedWithCurrentItem = true;
        }

        public bool IsSynchronizedWithCurrentItem { get; set; }

        public DataContextHook HookFor
        {
            get { return (DataContextHook)GetValue(HookForProperty); }
            set { SetValue(HookForProperty, value); }
        } 
        
        public object DataContext
        {
            get { return GetValue(DataContextProperty); }
            set { SetValue(DataContextProperty, value); }
        }

        private static void OnHookForChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hook = d as DataContextHook;
            if (hook == null) { return; }

            var oldRod = e.OldValue as DataContextHook;
            var newRod = e.NewValue as DataContextHook;

            if (oldRod == newRod) { return; }

            if (oldRod != null) { oldRod.ClearValue(DataContextProperty); }
            if (newRod != null) { newRod.SetValue(DataContextProperty, hook.DataContext); }
        }

        private static void OnDataContextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var hook = d as DataContextHook;
            if (hook == null) { return; }

            if (hook.HookFor != null)
            {
                hook.HookFor.DataContext = e.NewValue;
            }
        }

        private static object OnDataContextCoerce(DependencyObject d, object value)
        {
            var hook = d as DataContextHook;
            if (hook == null) { return value; }

            if (hook.IsSynchronizedWithCurrentItem)
            {
                var view = CollectionViewSource.GetDefaultView(value);
                if (view != null)
                {
                    return view.CurrentItem;
                }
            }
            return value;
        }

        protected override Freezable CreateInstanceCore()
        {
            throw new NotImplementedException();
        }
    }
}