using System;
using System.Collections;
using System.Collections.Generic;
using Data.Spot;
using HEDev.UI;
using HEDev.UI.Layer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Spot
{
    public class SpotDetailsLayer : FadeLayerContent
    {
        public Image Texture;
        public TextMeshProUGUI Title;
        public TextMeshProUGUI Description;
        public TextMeshProUGUI Species;
        public TextMeshProUGUI Highlight;
            
        public void Initialize(SpotData spotData)
        {
            SpotDataBase.ShowSpotPicture(spotData, Texture);
            Title.text = spotData.Title;
            Description.text = spotData.Description;
            Species.text = spotData.OtherInfo[0];
            Highlight.text = spotData.OtherInfo[1];
        }
    }
}

