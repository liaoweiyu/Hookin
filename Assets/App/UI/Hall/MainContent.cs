using System;
using System.Collections;
using System.Collections.Generic;
using App.LoadingFunction;
using Data.Spot;
using HEDev.UI;
using HEDev.UI.Layer;
using UI.Spot;
using UnityEngine;

namespace UI.Hall
{
    public class MainContent : MonoBehaviour
    {
        public SpotItem HotSpotItem;
        public Button TipsButton;
        public Button MoreSpotButton;

        private void Awake()
        {
            MoreSpotButton.AddClick(ShowSpotList);
        }

        public void Initialize()
        {
            
        }

        private void LoadHotSpot()
        {
            HotSpotItem.SetData(SpotDataBase.SpotList[0]);
        }

        private void ShowSpotList()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/spot/SpotListLayer") as SpotListLayer;
            
            layer.Initialize();
        }
    }
}
