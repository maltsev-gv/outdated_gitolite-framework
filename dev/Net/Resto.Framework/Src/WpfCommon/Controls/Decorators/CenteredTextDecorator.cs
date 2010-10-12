using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Resto.Framework.WpfCommon.Controls.Decorators
{
    public class CenteredTextDecorator : Decorator
    {
        protected override Size ArrangeOverride(Size arrangeSize)
        {
            var element = Child as FrameworkElement;
            if (element == null)
                return base.ArrangeOverride(arrangeSize);

            element.Arrange(new Rect(arrangeSize));
            var contentBounds = VisualTreeHelper.GetContentBounds(element);

            if (contentBounds != Rect.Empty)
            {
                var marginTop = contentBounds.Top;
                var marginBottom = element.ActualHeight - contentBounds.Bottom;
                var centeredMargin = (marginTop + marginBottom)/2;

                element.Arrange(new Rect(new Point(0, centeredMargin - marginTop), arrangeSize));
            }
            return arrangeSize;
        }
    }
}
