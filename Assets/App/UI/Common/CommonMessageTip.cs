using App.LoadingFunction;
using App.UI.Call;
using HEDev.AssetBundles;
using HEDev.UI.Layer;
using DG.Tweening;
using HEDev.UI.Layer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace App.UI.Common
{
    public class CommonMessageTip : PopupLayerContent
    {
        [SerializeField] private Image backgroundIcon;
        [SerializeField] private TextMeshProUGUI messageTxt;

        private void Initialize(string message)
        {
            messageTxt.text = message;
            messageTxt.DOFade(0, 1, 1).SetLoops(2, LoopType.Yoyo);
            backgroundIcon.DOFade(0, 1, 1).SetLoops(2, LoopType.Yoyo).OnComplete(() => Destroy(gameObject));
        }

        public static void Create(string message)
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Tip,
                "ui/common/CommonMessageTip") as CommonMessageTip;
            
            layer.Initialize(message);
        }
    }
}
