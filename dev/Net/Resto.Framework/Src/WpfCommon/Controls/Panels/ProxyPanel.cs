using System;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using JetBrains.Annotations;
using Resto.Framework.Common;

namespace Resto.Framework.WpfCommon.Controls.Panels
{
    public sealed class ProxyPanel : Panel, IScrollInfo
    {
        public static DependencyProperty IsChildScrollInfoProperty =
            DependencyProperty.RegisterAttached("IsChildScrollInfo", typeof(bool), typeof(ProxyPanel), new HandleChangesPropertyMetadata(false, IsChildScrollInfoChanged));

        private static void IsChildScrollInfoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var proxyPanel = GetParentProxyPanel(d);
            proxyPanel.UnsubscribeGenerator();
            if ((bool)e.NewValue)
            {
                proxyPanel.childScrollInfo = (IScrollInfo) d;
                proxyPanel.SubscribeGenerator();
                proxyPanel.InvalidateMeasure();
            }
        }

        private void SubscribeGenerator()
        {
            var generator = GetItemContainerGeneratorForPanel();
            if (generator != null)
                generator.ItemsChanged += ItemContainerGeneratorItemsChanged;
        }

        private void UnsubscribeGenerator()
        {
            var generator = GetItemContainerGeneratorForPanel();
            if (generator != null)
                generator.ItemsChanged -= ItemContainerGeneratorItemsChanged;
        }

        [CanBeNull]
        private ItemContainerGenerator GetItemContainerGeneratorForPanel()
        {
            if (ChildPanel == null)
                return null;
            var itemsOwner = ItemsControl.GetItemsOwner(ChildPanel);
            return itemsOwner == null ? null : itemsOwner.ItemContainerGenerator;
        }

        private void ItemContainerGeneratorItemsChanged(object sender, ItemsChangedEventArgs args)
        {
            switch (args.Action)
            {
                case NotifyCollectionChangedAction.Add:
                case NotifyCollectionChangedAction.Remove:
                    InvalidateArrange();
                    break;
                case NotifyCollectionChangedAction.Reset:
                    InvalidateMeasure();
                    break;
                default:
                    break;
            }
        }

        private static ProxyPanel GetParentProxyPanel(DependencyObject d)
        {
            return (ProxyPanel)VisualTreeHelper.GetParent(d);
        }

        public static bool GetIsChildScrollInfo([NotNull] IScrollInfo element)
        {
            if (element == null) 
                throw new ArgumentNullException("element");

            return (bool)((DependencyObject)element).GetValue(IsChildScrollInfoProperty);
        }

        public static void SetIsChildScrollInfo([NotNull] IScrollInfo element, bool value)
        {
            if (element == null) 
                throw new ArgumentNullException("element");

            ((DependencyObject)element).SetValue(IsChildScrollInfoProperty, value);
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            foreach (var child in InternalChildren.OfType<FrameworkElement>())
            {
                child.Measure(availableSize);
            }
            return availableSize;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            ChildPanel.Arrange(new Rect(new Point(0d, 0d), finalSize));
            var finalRect = new Rect(-childScrollInfo.HorizontalOffset, -childScrollInfo.VerticalOffset, childScrollInfo.ExtentWidth, childScrollInfo.ExtentHeight);

            foreach (var child in InternalChildren.OfType<FrameworkElement>().Where(fe => fe != childScrollInfo))
            {
                child.Arrange(finalRect);
            }
            return finalSize;
        }

        private IScrollInfo childScrollInfo = new NullScrollInfo();

        private Panel ChildPanel
        {
            get { return childScrollInfo as Panel; }
        }

        public void LineUp()
        {
            childScrollInfo.LineUp();
            InvalidateArrange();
        }

        public void LineDown()
        {
            childScrollInfo.LineDown();
            InvalidateArrange();
        }

        public void LineLeft()
        {
            childScrollInfo.LineLeft();
            InvalidateArrange();
        }

        public void LineRight()
        {
            childScrollInfo.LineRight();
            InvalidateArrange();
        }

        public void PageUp()
        {
            childScrollInfo.PageUp();
            InvalidateArrange();
        }

        public void PageDown()
        {
            childScrollInfo.PageDown();
            InvalidateArrange();
        }

        public void PageLeft()
        {
            childScrollInfo.PageLeft();
            InvalidateArrange();
        }

        public void PageRight()
        {
            childScrollInfo.PageRight();
            InvalidateArrange();
        }

        public void MouseWheelUp()
        {
            childScrollInfo.MouseWheelUp();
            InvalidateArrange();
        }

        public void MouseWheelDown()
        {
            childScrollInfo.MouseWheelDown();
            InvalidateArrange();
        }

        public void MouseWheelLeft()
        {
            childScrollInfo.MouseWheelLeft();
            InvalidateArrange();
        }

        public void MouseWheelRight()
        {
            childScrollInfo.MouseWheelRight();
            InvalidateArrange();
        }

        public void SetHorizontalOffset(double offset)
        {
            childScrollInfo.SetHorizontalOffset(offset);
            InvalidateArrange();
        }

        public void SetVerticalOffset(double offset)
        {
            childScrollInfo.SetVerticalOffset(offset);
            InvalidateArrange();
        }

        public Rect MakeVisible(Visual visual, Rect rectangle)
        {
            var rect = childScrollInfo.MakeVisible(visual, rectangle);
            InvalidateArrange();
            return rect;
        }

        public bool CanVerticallyScroll
        {
            get { return childScrollInfo.CanVerticallyScroll; }
            set { childScrollInfo.CanVerticallyScroll = value; }
        }

        public bool CanHorizontallyScroll
        {
            get { return childScrollInfo.CanHorizontallyScroll; }
            set { childScrollInfo.CanHorizontallyScroll = value; }
        }

        public double ExtentWidth
        {
            get { return childScrollInfo.ExtentWidth; }
        }

        public double ExtentHeight
        {
            get { return childScrollInfo.ExtentHeight; }
        }

        public double ViewportWidth
        {
            get { return childScrollInfo.ViewportWidth; }
        }

        public double ViewportHeight
        {
            get { return childScrollInfo.ViewportHeight; }
        }

        public double HorizontalOffset
        {
            get { return childScrollInfo.HorizontalOffset; }
        }

        public double VerticalOffset
        {
            get { return childScrollInfo.VerticalOffset; }
        }

        public ScrollViewer ScrollOwner
        {
            get { return childScrollInfo.ScrollOwner; }
            set
            {
                childScrollInfo.ScrollOwner = value;
                InvalidateMeasure();
            }
        }

        private class NullScrollInfo : IScrollInfo
        {
            public void LineUp()
            {
            }

            public void LineDown()
            {
            }

            public void LineLeft()
            {
            }

            public void LineRight()
            {
            }

            public void PageUp()
            {
            }

            public void PageDown()
            {
            }

            public void PageLeft()
            {
            }

            public void PageRight()
            {
            }

            public void MouseWheelUp()
            {
            }

            public void MouseWheelDown()
            {
            }

            public void MouseWheelLeft()
            {
            }

            public void MouseWheelRight()
            {
            }

            public void SetHorizontalOffset(double offset)
            {
            }

            public void SetVerticalOffset(double offset)
            {
            }

            public Rect MakeVisible(Visual visual, Rect rectangle)
            {
                return Rect.Empty;
            }

            public bool CanVerticallyScroll
            {
                get { return false; }
                set { }
            }

            public bool CanHorizontallyScroll
            {
                get { return false; }
                set { }
            }

            public double ExtentWidth
            {
                get { return 0; }
            }

            public double ExtentHeight
            {
                get { return 0; }
            }

            public double ViewportWidth
            {
                get { return 0; }
            }

            public double ViewportHeight
            {
                get { return 0; }
            }

            public double HorizontalOffset
            {
                get { return 0; }
            }

            public double VerticalOffset
            {
                get { return 0; }
            }

            public ScrollViewer ScrollOwner
            {
                get { return null; }
                set { }
            }
        }
    }
}
