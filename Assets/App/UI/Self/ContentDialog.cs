using System;
using System.Collections.Generic;
using System.Linq;
using App.Config;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Self
{
    public class ContentDialog : FadeLayerContent
    {
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private GameObject _content;
        [SerializeField] private GameObject _content2;

        public void InitializeUserAgreement()
        {
            _title.text = "User Agreement";
            _content2.gameObject.SetActive(true);
        }


        public void InitializePrivacy()
        {
            _title.text = "Privacy";
            _content.gameObject.SetActive(true);
        }

    }
}
