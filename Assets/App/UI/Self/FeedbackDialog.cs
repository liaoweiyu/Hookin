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
    public class FeedbackDialog : FadeLayerContent
    {
        [SerializeField] private TMP_InputField _feedbackInput;

        public void OnClickSubmit()
        {
            CommonMessageTip.Create("Submit Success!");
            Close();
        }
        
    }
}
