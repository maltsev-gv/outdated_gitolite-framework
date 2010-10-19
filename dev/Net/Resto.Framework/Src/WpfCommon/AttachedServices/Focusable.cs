using System;
using System.Windows;
using System.Windows.Controls;
using JetBrains.Annotations;

namespace Resto.Framework.WpfCommon.AttachedServices
{
    /// <summary>
    /// Добавляет <see cref="TextBox" /> следующую логику:
    /// <list type="bullet">
    ///     <item><description>устанавливает фокус на <see cref="TextBox" />, когда он становится видимым</description></item>
    ///     <item><description>не дает убрать фокус с <see cref="TextBox" />'а</description></item>
    /// </list>
    /// </summary>
    public static class Focusable
    {
        #region Attached Props
        [UsedImplicitly]
        public static readonly DependencyProperty FocusWhenIsVisibleProperty = DependencyProperty.RegisterAttached(
            "FocusWhenIsVisible", typeof(bool), typeof(TextBox), new PropertyMetadata(false, FocusWhenIsVisiblePropertyChanged));

        private static void FocusWhenIsVisiblePropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            var textBox = (TextBox)dependencyObject;
            if (GetFocusWhenIsVisible(textBox))
            {
                textBox.IsVisibleChanged += TextBoxIsVisibleChangedHandler;
                textBox.PreviewLostKeyboardFocus += TextBoxPreviewLostKeyboardFocusHandler;
            }
            else
            {
                textBox.IsVisibleChanged -= TextBoxIsVisibleChangedHandler;
                textBox.PreviewLostKeyboardFocus -= TextBoxPreviewLostKeyboardFocusHandler;
            }
        }

        private static void TextBoxPreviewLostKeyboardFocusHandler(object sender, System.Windows.Input.KeyboardFocusChangedEventArgs e)
        {
            e.Handled = true;
        }

        private static void TextBoxIsVisibleChangedHandler(object sender, DependencyPropertyChangedEventArgs e)
        {
            var textBox = (TextBox)sender;
            if (textBox.IsVisible)
                textBox.Focus();
        }

        #endregion

        #region AttachedProps Getters/Setters

        [UsedImplicitly]
        public static bool GetFocusWhenIsVisible([NotNull] TextBox textBox)
        {
            if (textBox == null)
                throw new ArgumentNullException("textBox");

            return (bool)textBox.GetValue(FocusWhenIsVisibleProperty);
        }

        [UsedImplicitly]
        public static void SetFocusWhenIsVisible([NotNull] TextBox textBox, bool value)
        {
            if (textBox == null)
                throw new ArgumentNullException("textBox");

            textBox.SetValue(FocusWhenIsVisibleProperty, value);
        }
        #endregion
    }
}
