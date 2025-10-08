using System;
using System.Collections;
using System.Collections.Generic;
using App.LoadingFunction;
using App.UI.Common;
using Data.Spot;
using UnityEngine;
using HEDev.UI;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;
using Button = HEDev.UI.Button;

namespace UI.Spot
{
    public class SpotItem : MonoBehaviour
    {
        public Image Picture;
        public TextMeshProUGUI Title;
        public TextMeshProUGUI Description;
        public Button DetailsButton;
        public GameObject Hot;

        private SpotData _spotData;
        private void Awake()
        {
            DetailsButton.AddClick(ShowDetails);
        }

        public void SetData(SpotData spotData)
        {
            _spotData = spotData;
            SpotDataBase.ShowSpotPicture(spotData, Picture);
            Title.text = spotData.Title;
            Description.text = spotData.Description;
        }

        private void ShowDetails()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/spot/SpotDetailsLayer") as SpotDetailsLayer;
            
            layer.Initialize(_spotData);
        }
    }
}

