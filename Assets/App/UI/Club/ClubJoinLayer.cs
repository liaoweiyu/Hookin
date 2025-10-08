using System;
using System.Collections;
using System.Collections.Generic;
using Data.Club;
using Data.Spot;
using Data.User;
using HEDev.UI;
using HEDev.UI.Layer;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Button = HEDev.UI.Button;

namespace UI.Club
{
    public class ClubJoinLayer : FadeLayerContent
    {
        public TextMeshProUGUI ClubName;
        public TextMeshProUGUI Description;
        public Image Head;
        public TextMeshProUGUI MemberTitle;
        public Transform HeadNode;
        public TextMeshProUGUI TimeText;
        public TextMeshProUGUI LocationText;
        public TextMeshProUGUI TipsText;
        public Button JoinButton;

        private int _clubID;
        private void Awake()
        {
            JoinButton.AddClick(JoinClub);
        }

        public void Initialize(int id)
        {
            _clubID = id;
            var selfUserData = UserDataBase.GetSelfUserData();
            var selfClub = id == selfUserData.ClubID;
            var clubData = ClubDataBase.GetClubData(id);

            ClubName.text = clubData.ClubName;
            Description.text = clubData.Description;
            MemberTitle.text = $"Members ({clubData.MemberList.Count}/8)";
            TimeText.text = clubData.Time;
            LocationText.text = clubData.Location;
            TipsText.text = clubData.Tips;
            JoinButton.gameObject.SetActive(!selfClub);
        }

        private void JoinClub()
        {
            ClubDataBase.JoinClub(_clubID);
        }
    }
}

