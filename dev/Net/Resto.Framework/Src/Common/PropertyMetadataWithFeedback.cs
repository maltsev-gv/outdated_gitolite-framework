using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using JetBrains.Annotations;

namespace Resto.Framework.Common
{
    public sealed class PropertyMetadataWithFeedback : HandleChangesPropertyMetadata
    {
        private DependencyProperty feedbackDp;
        private static readonly Dictionary<DependencyProperty, DependencyProperty> FeedbackDps = new Dictionary<DependencyProperty, DependencyProperty>();

        #region ctor
        public PropertyMetadataWithFeedback()
        { }

        public PropertyMetadataWithFeedback(object defaultValue)
            : base(defaultValue) { }

        public PropertyMetadataWithFeedback(object defaultValue, FrameworkPropertyMetadataOptions flags) 
            : base(defaultValue, flags) { }

        public PropertyMetadataWithFeedback(object defaultValue, PropertyChangedCallback propertyChangedCallback)
            : base(defaultValue, propertyChangedCallback) { }

        public PropertyMetadataWithFeedback(PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(propertyChangedCallback, coerceValueCallback) { }

        public PropertyMetadataWithFeedback(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback)
            : base(defaultValue, flags, propertyChangedCallback) { }

        public PropertyMetadataWithFeedback(CoerceValueCallback coerceValueCallback)
            : base(null, coerceValueCallback) { }

        public PropertyMetadataWithFeedback(PropertyChangedCallback propertyChangedCallback)
            : base(propertyChangedCallback) { }
        
        public PropertyMetadataWithFeedback(object defaultValue, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(defaultValue, propertyChangedCallback, coerceValueCallback) { }

        public PropertyMetadataWithFeedback(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback)
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback) { }

        public PropertyMetadataWithFeedback(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback, bool isAnimationProhibited)
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback, isAnimationProhibited) { }

        public PropertyMetadataWithFeedback(object defaultValue, FrameworkPropertyMetadataOptions flags, PropertyChangedCallback propertyChangedCallback, CoerceValueCallback coerceValueCallback, bool isAnimationProhibited, UpdateSourceTrigger defaultUpdateSourceTrigger) 
            : base(defaultValue, flags, propertyChangedCallback, coerceValueCallback, isAnimationProhibited, defaultUpdateSourceTrigger) { }
        #endregion

        protected override void OnApply(DependencyProperty dp, [NotNull] Type targetType)
        {
            if (!(typeof(DependencyObject).IsAssignableFrom(dp.PropertyType)))
                throw new InvalidOperationException("PropertyMetadataWithFeedback can be used only with DependencyProperties with property type, derived from DependencyObject");

            CreateFeedbackDp(dp.Name, dp.PropertyType);
            FeedbackDps[dp] = feedbackDp;
            base.OnApply(dp, targetType);
        }

        protected override void OnPropertyChangedOverride(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue != null)
                GetFeedbackList(e.OldValue, feedbackDp).Remove(dependencyObject);
            if (e.NewValue != null)
                GetFeedbackList(e.NewValue, feedbackDp).Add(dependencyObject);
        }

        public static DependencyObject[] GetReferenceBy(DependencyObject d, DependencyProperty dp)
        {
            DependencyProperty feedbackDp;
            if (!FeedbackDps.TryGetValue(dp, out feedbackDp))
                throw new InvalidOperationException(string.Format("No feedback dependency property defined for {0}", dp));
            if (!dp.PropertyType.IsAssignableFrom(d.GetType()))
                throw new InvalidOperationException(string.Format("Dependency property type {0} cannot be assignable from type {1}", dp.PropertyType, d.GetType()));

            return GetFeedbackList(d, feedbackDp).ToArray();
        }

        private void CreateFeedbackDp(string dpName, Type propertyType)
        {
            var name = string.Format("{0}_{1}_{2}_feedback", dpName, propertyType.FullName);
            feedbackDp = DependencyProperty.Register(name, typeof(List<DependencyObject>), propertyType, new PropertyMetadata(null));
        }

        private static List<DependencyObject> GetFeedbackList(object obj, DependencyProperty feedbackDp)
        {
            var d = (DependencyObject) obj;
            return (List<DependencyObject>)d.GetValue(feedbackDp) ?? InitFeedbackList(d, feedbackDp);
        }

        private static List<DependencyObject> InitFeedbackList(DependencyObject d, DependencyProperty feedbackDp)
        {
            var list = new List<DependencyObject>();
            d.SetValue(feedbackDp, list);
            return list;
        }
    }
}
