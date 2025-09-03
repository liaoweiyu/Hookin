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
    public class ChatItem : MonoBehaviour
    {
        [SerializeField] private Image _charHead;
        [SerializeField] private TextMeshProUGUI _content;

        public void SetData(string head, string content)
        {
            var headRef = AssetRef.Parse(head);
            _charHead.sprite = headRef.Load<Sprite>();
            _content.text = content;
        }

        public void SetData(ChatData chatData)
        {
            SetData(chatData.HeadIcon, chatData.Content);
        }
    }
}
