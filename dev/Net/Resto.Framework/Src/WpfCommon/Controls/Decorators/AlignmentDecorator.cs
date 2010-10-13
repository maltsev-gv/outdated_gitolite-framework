using System.Windows;
using System.Windows.Controls;

namespace Resto.Framework.WpfCommon.Controls.Decorators
{
    /// <summary>
    /// Выравнивает дочерний элемент в соответствии с <see cref="HorizontalContentAlignment"/> и <see cref="VerticalContentAlignment"/>
    /// в случае, когда дочерний элемент не может занять все отведенное для него место (например, из-за ограничения <see cref="FrameworkElement.MaxHeight"/> или 
    /// <see cref="FrameworkElement.MaxWidth"/>).
    /// В случае, если дочерний элемент в состоянии занять все пространство, ведет себя как обычный <see cref="Decorator"/> (то есть никак себя не проявляет).
    /// </summary>
    public class AlignmentDecorator : Decorator
    {
        public static DependencyProperty VerticalContentAlignmentProperty =
            DependencyProperty.Register("VerticalContentAlignment", typeof(VerticalAlignment),
            typeof(AlignmentDecorator), new FrameworkPropertyMetadata(VerticalAlignment.Stretch, FrameworkPropertyMetadataOptions.AffectsArrange));

        public static DependencyProperty HorizontalContentAlignmentProperty =
            DependencyProperty.Register("HorizontalContentAlignment", typeof(HorizontalAlignment),
            typeof(AlignmentDecorator), new FrameworkPropertyMetadata(HorizontalAlignment.Stretch, FrameworkPropertyMetadataOptions.AffectsArrange));

        /// <summary>
        /// Значение горизонтального выравнивания дочернего элемента.
        /// </summary>
        /// <remarks>
        /// Значение по умолчанию <see cref="HorizontalAlignment.Stretch"/>.
        /// Значение <see cref="HorizontalAlignment.Stretch"/> по поведению аналогично значению <see cref="HorizontalAlignment.Center"/>.
        /// </remarks>
        public HorizontalAlignment HorizontalContentAlignment
        {
            get { return (HorizontalAlignment)GetValue(HorizontalContentAlignmentProperty); }
            set { SetValue(HorizontalContentAlignmentProperty, value); }
        }

        /// <summary>
        /// Значение вертикального выравнивания дочернего элемента.
        /// </summary>
        /// <remarks>
        /// Значение по умолчанию <see cref="VerticalAlignment.Stretch"/>.
        /// Значение <see cref="VerticalAlignment.Stretch"/> по поведению аналогично значению <see cref="HorizontalAlignment.Center"/>.
        /// </remarks>
        public VerticalAlignment VerticalContentAlignment
        {
            get { return (VerticalAlignment)GetValue(VerticalContentAlignmentProperty); }
            set { SetValue(VerticalContentAlignmentProperty, value); }
        }

        protected override Size ArrangeOverride(Size arrangeSize)
        {
            if (Child == null ||
                (VerticalContentAlignment == VerticalAlignment.Stretch && HorizontalContentAlignment == HorizontalAlignment.Stretch))
                return base.ArrangeOverride(arrangeSize);

            Child.Arrange(new Rect(0, 0, arrangeSize.Width, arrangeSize.Height));

            Size arrangedSize = GetArrangedSize(Child);

            //Дочерний элемент занял все место, делать выравнивание не нужно
            if (arrangedSize.Height >= arrangeSize.Height && arrangedSize.Width >= arrangeSize.Width)
                return arrangeSize;

            var x = GetX(HorizontalContentAlignment, arrangedSize.Width, arrangeSize.Width);
            var y = GetY(VerticalContentAlignment, arrangedSize.Height, arrangeSize.Height);

            Child.Arrange(new Rect(x, y, arrangedSize.Width, arrangedSize.Height));

            return arrangeSize;

        }

        private Size GetArrangedSize(UIElement child)
        {
            var frameworkElement = child as FrameworkElement;

            if (frameworkElement != null)
                return new Size(frameworkElement.ActualWidth, frameworkElement.ActualHeight);

            return RenderSize;
        }

        private static double GetY(VerticalAlignment verticalContentAlignment, double desiredHeight, double arrangeHeight)
        {
            if (verticalContentAlignment == VerticalAlignment.Top || desiredHeight >= arrangeHeight)
                return 0;

            var freeSpace = arrangeHeight - desiredHeight;
            return verticalContentAlignment == VerticalAlignment.Bottom ? freeSpace : freeSpace / 2;
        }

        private static double GetX(HorizontalAlignment horizontalContentAlignment, double desiredWidth, double arrangeWidth)
        {
            if (horizontalContentAlignment == HorizontalAlignment.Left || desiredWidth >= arrangeWidth)
                return 0;

            var freeSpace = arrangeWidth - desiredWidth;
            return horizontalContentAlignment == HorizontalAlignment.Right ? freeSpace : freeSpace / 2;
        }
    }
}
