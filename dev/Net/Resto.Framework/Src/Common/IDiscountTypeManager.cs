using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.ComponentModel;

namespace Resto.Framework.Common
{
    public interface IDiscountTypeManager
    {
        void LoadDiscountData();

        void SubscribeToDiscountTypeListUpdate(Component component, EventHandler eventHandler);
        void SubscribeToDiscountPeriodListUpdate(Component component, EventHandler eventHandler);
        
        IList GetDiscountTypeList(bool showDeactivated);
        IList GetDiscountPeriodList();

        bool AddDiscountType(object nativeDiscountType, out string errorMsg);
        bool AddDiscountPeriod(object nativeDiscountPeriod, out string errorMsg);

        bool UpdateDiscountType(object nativeDiscountType, out string errorMsg);
        bool UpdateDiscountPeriod(object nativeDiscountPeriod, out string errorMsg);

        bool DeleteDiscountType(object nativeDiscountType, out string errorMsg);
        bool DeleteDiscountPeriod(object nativeDiscountPeriod, out string errorMsg);

        bool RestoreDiscountType(object nativeDiscountType, out string errorMsg);

        IList GetReference(DiscountReferenceType referenceType);
    }

    /// <summary>
    /// Add any new reference type here.
    /// </summary>
    public enum DiscountReferenceType
    {
        Roles
    }
}
