using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using System.ComponentModel;

namespace Resto.Framework.Common
{
    public interface IDiscountStrategyManager
    {
        void LoadDiscountData();

        void SubscribeToDiscountStrategyListUpdate(Component component, EventHandler eventHandler);
        void SubscribeToDiscountPeriodListUpdate(Component component, EventHandler eventHandler);
        
        IList GetDiscountStrategyList(bool showDeactivated);
        IList GetDiscountPeriodList();

        bool AddDiscountStrategy(object nativeDiscountStrategy, out string errorMsg);
        bool AddDiscountPeriod(object nativeDiscountPeriod, out string errorMsg);

        bool UpdateDiscountStrategy(object nativeDiscountStrategy, out string errorMsg);
        bool UpdateDiscountPeriod(object nativeDiscountPeriod, out string errorMsg);

        bool DeleteDiscountStrategy(object nativeDiscountStrategy, out string errorMsg);
        bool DeleteDiscountPeriod(object nativeDiscountPeriod, out string errorMsg);

        IList GetRoles();
    }
}
