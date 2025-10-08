using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Data.Spot
{
    public class SpotDataBase
    {
        public static List<SpotData> SpotList = new();

        public static void ShowSpotPicture(SpotData spotData, Image image)
        {
            image.sprite = AssetRef.Parse(spotData.PicPath).Load<Sprite>();
        }
    }

    public class SpotData
    {
        public int SpotID;
        public string Title;
        public string Description;
        public List<string> OtherInfo;
        public int Score;
        public string PicPath;
    }
    
}

