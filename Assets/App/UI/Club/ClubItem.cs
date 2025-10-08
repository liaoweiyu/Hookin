using System;
using System.Collections;
using System.Collections.Generic;
using App.LoadingFunction;
using UnityEngine;
using HEDev.UI;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;
using UI.Spot;
using Button = HEDev.UI.Button;

namespace UI.Club
{
    public class ClubItem : MonoBehaviour
    {
        public Image Head;
        public TextMeshProUGUI Name;
        public TextMeshProUGUI Time;
        public TextMeshProUGUI Location;
        public TextMeshProUGUI Member;
        public Button _itemButton;
        public Button _tipsButton;

        private int _clubID;
        private void Awake()
        {
            _itemButton.AddClick(ShowDetails);
            _tipsButton.AddClick(ShowTips);
        }

        public void SetData(int id)
        {
            _clubID = id;
        }

        private void ShowDetails()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/club/ClubJoinLayer") as ClubJoinLayer;
            
            layer.Initialize(_clubID);
        }

        private void ShowTips()
        {
            
        }
    }
}

