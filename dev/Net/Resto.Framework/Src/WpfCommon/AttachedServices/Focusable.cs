using System;
using System.Windows;
using System.Windows.Controls;
using JetBrains.Annotations;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    /// <summary>
    /// Добавляет <see cref="UIElement" /> следующую логику:
    /// <list type="bullet">
    ///     <item><description>устанавливает фокус на <see cref="UIElement" />, когда он становится видимым</description></item>
    /// </list>
    /// </summary>
    public static class Focusable
    {
        #region Attached Props
        [UsedImplicitly]
        public static readonly DependencyProperty FocusWhenIsVisibleProperty = DependencyProperty.RegisterAttached(
            "FocusWhenIsVisible", typeof(bool), typeof(UIElement), new PropertyMetadata(false, FocusWhenIsVisiblePropertyChanged));

        private static void FocusWhenIsVisiblePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var uiElement = (UIElement)dependencyObject;
            if (GetFocusWhenIsVisible(uiElement))
            {
                uiElement.IsVisibleChanged += UiElementIsVisibleChangedHandler;
            }
            else
            {
                uiElement.IsVisibleChanged -= UiElementIsVisibleChangedHandler;
            }
        }

        private static void UiElementIsVisibleChangedHandler(object sender, DependencyPropertyChangedEventArgs e)
        {
            var uiElement = (UIElement)sender;
            if (uiElement.IsVisible)
                uiElement.Focus();
        }

        #endregion

        #region AttachedProps Getters/Setters

        [UsedImplicitly]
        public static bool GetFocusWhenIsVisible([NotNull] UIElement uiElement)
        {
            if (uiElement == null)
                throw new ArgumentNullException("uiElement");

            return (bool)uiElement.GetValue(FocusWhenIsVisibleProperty);
        }

        [UsedImplicitly]
        public static void SetFocusWhenIsVisible([NotNull] UIElement uiElement, bool value)
        {
            if (uiElement == null)
                throw new ArgumentNullException("uiElement");

            uiElement.SetValue(FocusWhenIsVisibleProperty, value);
        }
        #endregion
    }
}
