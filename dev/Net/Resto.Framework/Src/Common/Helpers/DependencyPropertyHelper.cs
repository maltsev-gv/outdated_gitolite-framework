using System;
using System.ComponentModel;
using System.Windows;

namespace Resto.Framework.Src.Common.Helpers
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
    }
}
