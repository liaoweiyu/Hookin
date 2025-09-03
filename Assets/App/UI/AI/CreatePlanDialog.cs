using System;
using System.Collections.Generic;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;

namespace App.UI.AI
{
    public class CreatePlanDialog : FadeLayerContent
    {
        [SerializeField] private TMP_InputField _ageInput;
        [SerializeField] private TMP_InputField _strokesInput;
        [SerializeField] private TMP_InputField _periodInput;
        [SerializeField] private TMP_InputField _issuesInput;
        [SerializeField] private TMP_InputField _objectivesInput;
        
        private int _needCoinCount = 300;
        public void Initialize()
        {

        }

        public void OnClickCreate()
        {
            if (UserDataManger.Instance.GetCoinCount() < _needCoinCount)
            {
                CommonMessageTip.Create("Not enough coins!");
                return;
            }
            
            Close();
            UserDataManger.Instance.ConsumeCoinCount(_needCoinCount);
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/ai/CreatePlanResultDialog") as CreatePlanResultDialog;
            
            layer.Initialize();
        }

    }
}
