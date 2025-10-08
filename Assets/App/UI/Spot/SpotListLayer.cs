using System;
using System.Collections;
using System.Collections.Generic;
using Data.Spot;
using HEDev.UI;
using HEDev.UI.Layer;
using UnityEngine;

namespace UI.Spot
{
    public class SpotListLayer : FadeLayerContent
    {
        public List<SpotItem> SpotItemList = new();

        public void Initialize()
        {
            var spotDataList = SpotDataBase.SpotList;
            for (int i = 0; i < SpotItemList.Count; ++i)
            {
                if (i < spotDataList.Count)
                {
                    SpotItemList[i].SetData(spotDataList[i]);
                }
            }
        }
    }
}

