using System;
using System.ServiceModel.Configuration;

namespace Resto.Framework.WcfCommon.ErrorHandling
{
    public sealed class RestErrorHandlingElement : BehaviorExtensionElement
    {
        protected override object CreateBehavior()
        {
            return new RestErrorHandlingBehavior();
        }

        public override Type BehaviorType
        {
            get { return typeof(RestErrorHandlingBehavior); }
        }
    }
}