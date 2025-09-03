using System;
using App.LoadingFunction;
using App.UI.Call;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using TMPro;
using UnityEngine.UI;

namespace App.UI.AI
{
    public class AIChatDialog : FadeLayerContent
    {
        [SerializeField] private Transform _chatContent;
        [SerializeField] private TMP_InputField _selfInput;
        
        [SerializeField] private ChatItem _chatItemPrefab1;
        [SerializeField] private ChatItem _chatItemPrefab2;
        
        private UserData _userData;
        private EventSubscriber _eventSubscriber;
        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnAIChatDataUpdatedEvent>(OnSendMessageUpdated);
        }
        
        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        private void OnSendMessageUpdated(OnAIChatDataUpdatedEvent evt)
        {
            var chatData =  evt.ChatData;
            var item = Instantiate(_chatItemPrefab1, _chatContent);
                
            item.SetData(chatData);
        }

        public void Initialize(UserData userData)
        {
            _userData = userData;
            LoadChatLog();
        }

        private void LoadChatLog()
        {
            // var userChatData = UserDataManger.Instance.GetUserChatDataByID(_userData.ID);
            // if (userChatData != null)
            //     return;
            //
            // for (int i = 0; i < userChatData.ChatList.Count; ++i)
            // {
            //     var chatData = userChatData.ChatList[i];
            //     var item =  chatData.IsSelf ? 
            //         Instantiate(_chatItemPrefab2, _chatContent) : 
            //         Instantiate(_chatItemPrefab1, _chatContent);
            //     
            //     item.SetData(chatData);
            // }
        }

        public void OnClickSendMessage()
        {
            if (string.IsNullOrEmpty(_selfInput.text))
            {
                return;
            }

            var item = Instantiate(_chatItemPrefab2, _chatContent);
            var selfUserData = _userData;
            item.SetData(new ChatData()
            {
                HeadIcon = selfUserData.HeadIcon,
                Content = _selfInput.text,
                IsSelf = true,
            });

            StartCoroutine(UserDataManger.Instance.SendChat(-1, _selfInput.text));
            _selfInput.text = "";
        }
        
    }
}
