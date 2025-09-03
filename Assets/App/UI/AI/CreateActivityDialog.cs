using System;
using System.Collections.Generic;
using App.LoadingFunction;
using App.UI.AI;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Call
{
    public class CreateActivityDialog : FadeLayerContent
    {
        [SerializeField] private Transform _groupNode;

        private List<CommonToggleGroup> _groupItemList = new();
        private int _needCoinCount = 300;
        public void Initialize()
        {
            var childCount = _groupNode.childCount;
            for (int i = 0; i < childCount; ++i)
            {
                var value = Mathf.Max(UserDataManger.Instance.GetAIActivityToggleIndex(i), 0);
                var group = _groupNode.GetChild(i).Find("ToggleGroup").gameObject.GetComponent<CommonToggleGroup>();
                _groupItemList.Add(group);
                group.Initialize(value);
            }
        }

        public void OnClickCreate()
        {
            if (UserDataManger.Instance.GetCoinCount() < _needCoinCount)
            {
                CommonMessageTip.Create("Not enough coins!");
                return;
            }
            
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Popup,
                "ui/ai/CreateActivityResultDialog") as CreateActivityResultDialog;
            
            layer.Initialize(new List<string>()
            {
                _groupItemList[0].GetToggleContent(),
                _groupItemList[1].GetToggleContent(),
                _groupItemList[2].GetToggleContent(),
                _groupItemList[3].GetToggleContent(),
            },
            () =>
            {
                UserDataManger.Instance.ConsumeCoinCount(_needCoinCount);
                for (int i = 0; i < _groupItemList.Count; ++i)
                {
                    UserDataManger.Instance.SaveAIActivityToggleIndex(i, _groupItemList[i].GetToggleIndex());
                }
                CommonMessageTip.Create("Create Success!");
                Close();
            });
        }

    }
}
