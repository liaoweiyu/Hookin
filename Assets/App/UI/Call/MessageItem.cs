using System.Collections;
using System.Collections.Generic;
using App.LoadingFunction;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Call
{
    public class MessageItem : MonoBehaviour
    {
        [SerializeField] private Image _charHead;
        [SerializeField] private TextMeshProUGUI _charName;
        [SerializeField] private TextMeshProUGUI _content;

        private UserData _userData;
        public void SetData(UserData userData, string content)
        {
            _userData = userData;
            var headRef = AssetRef.Parse(userData.HeadIcon);
            _charHead.sprite = headRef.Load<Sprite>();
            _charName.text = userData.Name;
            _content.text = content;
        }

        public void OnClickShowDetails()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/common/ChatUserDialog") as ChatUserDialog;
            
            layer.Initialize(_userData);
        }
    }
}
