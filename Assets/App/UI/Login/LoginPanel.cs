using System.Collections;
using System.Collections.Generic;
using HEDev.UI;
using HEDev.UI.Layer;
using UnityEngine;

namespace UI.Login
{
    public class LoginPanel : FadeLayerContent
    {
        public Button LoginBtn;
        public Button SignUpBtn;
        public CanvasGroup LoginNode;
        public CanvasGroup SignUpNode;

        private void OnEnable()
        {
            LoginBtn.gameObject.SetActive(true);
            SignUpBtn.gameObject.SetActive(false);
            LoginNode.alpha = 1;
            SignUpNode.alpha = 0;
            LoginNode.interactable = true;
            SignUpNode.interactable = false;
        }
    }
}

