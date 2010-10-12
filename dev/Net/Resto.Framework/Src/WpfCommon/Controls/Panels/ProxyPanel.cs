using System;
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
            if ((bool)e.NewValue)
            {
                proxyPanel.ChildScrollInfo = (IScrollInfo) d;
                proxyPanel.InvalidateMeasure();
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
            var finalRect = new Rect(-ChildScrollInfo.HorizontalOffset, -ChildScrollInfo.VerticalOffset, ChildScrollInfo.ExtentWidth, ChildScrollInfo.ExtentHeight);

            foreach (var child in InternalChildren.OfType<FrameworkElement>().Where(fe => fe != ChildScrollInfo))
            {
                child.Arrange(finalRect);
            }
            return finalSize;
        }

        private IScrollInfo ChildScrollInfo = new NullScrollInfo();

        private Panel ChildPanel
        {
            get { return ChildScrollInfo as Panel; }
        }

        public void LineUp()
        {
            ChildScrollInfo.LineUp();
            InvalidateArrange();
        }

        public void LineDown()
        {
            ChildScrollInfo.LineDown();
            InvalidateArrange();
        }

        public void LineLeft()
        {
            ChildScrollInfo.LineLeft();
            InvalidateArrange();
        }

        public void LineRight()
        {
            ChildScrollInfo.LineRight();
            InvalidateArrange();
        }

        public void PageUp()
        {
            ChildScrollInfo.PageUp();
            InvalidateArrange();
        }

        public void PageDown()
        {
            ChildScrollInfo.PageDown();
            InvalidateArrange();
        }

        public void PageLeft()
        {
            ChildScrollInfo.PageLeft();
            InvalidateArrange();
        }

        public void PageRight()
        {
            ChildScrollInfo.PageRight();
            InvalidateArrange();
        }

        public void MouseWheelUp()
        {
            ChildScrollInfo.MouseWheelUp();
            InvalidateArrange();
        }

        public void MouseWheelDown()
        {
            ChildScrollInfo.MouseWheelDown();
            InvalidateArrange();
        }

        public void MouseWheelLeft()
        {
            ChildScrollInfo.MouseWheelLeft();
            InvalidateArrange();
        }

        public void MouseWheelRight()
        {
            ChildScrollInfo.MouseWheelRight();
            InvalidateArrange();
        }

        public void SetHorizontalOffset(double offset)
        {
            ChildScrollInfo.SetHorizontalOffset(offset);
            InvalidateArrange();
        }

        public void SetVerticalOffset(double offset)
        {
            ChildScrollInfo.SetVerticalOffset(offset);
            InvalidateArrange();
        }

        public Rect MakeVisible(Visual visual, Rect rectangle)
        {
            var rect = ChildScrollInfo.MakeVisible(visual, rectangle);
            InvalidateArrange();
            return rect;
        }

        public bool CanVerticallyScroll
        {
            get { return ChildScrollInfo.CanVerticallyScroll; }
            set { ChildScrollInfo.CanVerticallyScroll = value; }
        }

        public bool CanHorizontallyScroll
        {
            get { return ChildScrollInfo.CanHorizontallyScroll; }
            set { ChildScrollInfo.CanHorizontallyScroll = value; }
        }

        public double ExtentWidth
        {
            get { return ChildScrollInfo.ExtentWidth; }
        }

        public double ExtentHeight
        {
            get { return ChildScrollInfo.ExtentHeight; }
        }

        public double ViewportWidth
        {
            get { return ChildScrollInfo.ViewportWidth; }
        }

        public double ViewportHeight
        {
            get { return ChildScrollInfo.ViewportHeight; }
        }

        public double HorizontalOffset
        {
            get { return ChildScrollInfo.HorizontalOffset; }
        }

        public double VerticalOffset
        {
            get { return ChildScrollInfo.VerticalOffset; }
        }

        public ScrollViewer ScrollOwner
        {
            get { return ChildScrollInfo.ScrollOwner; }
            set
            {
                ChildScrollInfo.ScrollOwner = value;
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
