using System;
using System.Windows;
using System.Windows.Controls;

namespace Resto.Framework.WpfCommon.Controls.Decorators
{
    public class FillDecorator : Decorator
    {
        protected override Size MeasureOverride(Size constraint)
        {
            var child = Child as FrameworkElement;

            var result = base.MeasureOverride(constraint);

            if (child == null)
                return result;

            if (child.MaxWidth != double.PositiveInfinity)
                constraint.Width = Math.Min(constraint.Width, Math.Max(result.Width, child.MaxWidth));
            
            if (child.MaxHeight != double.PositiveInfinity)
                constraint.Height = Math.Min(constraint.Height, Math.Max(result.Height, child.MaxHeight));

            //Если не удалось ограничить размеры (например, не задан child.MaxHeight и constraint.Height не ограничен), 
            //то возвращаем то, что посчитал MeasureOverride дочернего элемента
            if (constraint.Width == double.PositiveInfinity)
                constraint.Width = result.Width;

            if (constraint.Height == double.PositiveInfinity)
                constraint.Height = result.Height;
            
            return constraint;
        }
    }
}
