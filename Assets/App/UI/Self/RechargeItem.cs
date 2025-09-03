using App.IAP;
using UnityEngine;
using TMPro;

namespace App.UI.Self
{
    public class RechargeItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _coinCount;
        [SerializeField] private TextMeshProUGUI _price;
        
        private InappConfig _config;
        public void SetData(InappConfig config)
        {
            _config = config;
            _coinCount.text = config.DiamondCount.ToString();
            _price.text = IAPManager.Instance.GetLocalizedPrice(config);
        }

        public void OnClickPurchase()
        {
            IAPManager.Instance.Purchase(_config);
        }

    }
}
