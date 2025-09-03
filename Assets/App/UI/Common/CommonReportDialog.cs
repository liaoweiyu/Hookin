using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.Events;

namespace App.UI.Common
{
    public class CommonReportDialog : FadeLayerContent
    {
        private UnityAction<int> _callBack = null;
        public void Initialize(UnityAction<int> callBack)
        {
            _callBack = callBack;
        }
        
        public void OnClickReport()
        {
            _callBack?.Invoke(0);
            CommonMessageTip.Create("Report Submitted Success!");
            Close();
        }

        public void OnClickBlock()
        {
            _callBack?.Invoke(1);
            CommonMessageTip.Create("Block Success!");
            Close();
        }
    }
}
