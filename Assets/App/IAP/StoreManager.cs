using App.LocalData;
using App.UI.Common;
using App.UI.HtmlFunction;
using HEDev.EventSystem;
using HEDev.Singleton;
using UnityEngine.Purchasing;

namespace App.IAP
{
    public class StoreManager : Singleton<StoreManager>, IEventSender
    {
        EventDispatcher IEventSender.Dispatcher => EventDispatcher.Global;

        public void PurchaseCallBack(
            bool result,
            Product product,
            int code)
        {
            if (result)
            {
                var config = IAPManager.GetStoreConfig(product.definition.id);
                UserDataManger.Instance.AddCoinCount(config.DiamondCount);
                // LocalDataManager.Instance.AddGoldCount(config.DiamondCount);
                HtmlViewManager.Instance.ApplyPay(product);
                CommonMessageTip.Create("Purchase Success");
            }
            else
                CommonMessageTip.Create("Purchase failed");
        }
    }
}

