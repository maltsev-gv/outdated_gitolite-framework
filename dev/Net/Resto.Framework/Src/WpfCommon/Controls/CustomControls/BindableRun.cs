using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;

namespace Resto.Framework.WpfCommon.Controls.CustomControls
{
    public class BindableRun : Run
    {
        public static readonly DependencyProperty BoundTextProperty =
          DependencyProperty.Register("BoundText", typeof(string), typeof(BindableRun),
          new PropertyMetadata(OnBoundTextChanged));

        public BindableRun()
        {
            FixupDataContext(this);
        }

        private static void OnBoundTextChanged(DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            ((Run)d).Text = (string)e.NewValue;
        }

        public String BoundText
        {
            get { return (string)GetValue(BoundTextProperty); }
            set { SetValue(BoundTextProperty, value); }
        }

        public static void FixupDataContext(FrameworkContentElement element)
        {
            var b = new Binding(DataContextProperty.Name)
                        {
                            RelativeSource =
                                new RelativeSource(RelativeSourceMode.FindAncestor, typeof(FrameworkElement), 1)
                        };
            element.SetBinding(DataContextProperty, b);
        }

    }
}
