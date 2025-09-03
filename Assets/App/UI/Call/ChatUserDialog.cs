using System;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using TMPro;
using UnityEngine.UI;

namespace App.UI.Call
{
    public class ChatUserDialog : FadeLayerContent
    {
        [SerializeField] private TextMeshProUGUI _userName;
        [SerializeField] private Transform _chatContent;
        [SerializeField] private TMP_InputField _selfInput;
        [SerializeField] private GameObject _callButtonGo;
        
        [SerializeField] private ChatItem _chatItemPrefab1;
        [SerializeField] private ChatItem _chatItemPrefab2;
        
        private UserData _userData;
        private EventSubscriber _eventSubscriber;
        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnSendMessageEvent>(OnSendMessageUpdated);
            _eventSubscriber.Subscribe<OnCaredUserEvent>(OnCaredDataUpdated);
        }
        
        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }
        
        private void OnCaredDataUpdated(OnCaredUserEvent evt)
        {
            // _callButtonGo.SetActive(evt.UserData.Cared);
        }

        private void OnSendMessageUpdated(OnSendMessageEvent evt)
        {
            var chatData =  evt.ChatData;
            var item = chatData.IsSelf ? 
                Instantiate(_chatItemPrefab2, _chatContent) : 
                Instantiate(_chatItemPrefab1, _chatContent);
                
            item.SetData(chatData);
        }

        public void Initialize(UserData userData)
        {
            _userData = userData;
            _userName.text = userData.Name;
            // _callButtonGo.SetActive(userData.Cared);
            LoadChatLog();
        }

        private void LoadChatLog()
        {
            var userChatData = UserDataManger.Instance.GetUserChatDataByID(_userData.ID);
            if (userChatData == null)
                return;

            for (int i = 0; i < userChatData.ChatList.Count; ++i)
            {
                var chatData = userChatData.ChatList[i];
                var item =  chatData.IsSelf ? 
                    Instantiate(_chatItemPrefab2, _chatContent) : 
                    Instantiate(_chatItemPrefab1, _chatContent);
                
                item.SetData(chatData);
            }
        }

        public void OnClickSendMessage()
        {
            if (string.IsNullOrEmpty(_selfInput.text))
            {
                return;
            }
            
            UserDataManger.Instance.SendChatData(_userData, _selfInput.text);
            _selfInput.text = "";
        }
        
        public void OnClickCare()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Popup,
                "ui/common/CareUserDialog") as CareUserDialog;
            
            layer.Initialize(_userData);
        }

        public void OnClickCall()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/call/CallUserDialog") as CallUserDialog;
            
            layer.Initialize(_userData);
        }
    }
}
