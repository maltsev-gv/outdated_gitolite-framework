using System;
using System.ServiceModel.Configuration;

namespace Resto.Framework.WcfCommon.Internationalization
{
    public sealed class InternationalizationElement : BehaviorExtensionElement
    {
        protected override object CreateBehavior()
        {
            return new InternationalizationBehavior();
        }

        public override Type BehaviorType
        {
            get { return typeof(InternationalizationBehavior); }
        }
    }
}