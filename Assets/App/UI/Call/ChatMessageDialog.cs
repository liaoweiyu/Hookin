using System;
using System.Collections.Generic;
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
    public class ChatMessageDialog : FadeLayerContent
    {
        [SerializeField] private Transform _chatContent;
        [SerializeField] private MessageItem _chatItemPrefab;
        
        private UserChatData _userChatData;
        private List<MessageItem> _itemList = new();
        private EventSubscriber _eventSubscriber;
        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnSendMessageEvent>(OnSendMessageUpdated);
        }
        
        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        public void Initialize(UserChatData userChatData)
        {
            _userChatData = userChatData;

            LoadChatLog();
        }

        private void LoadChatLog()
        {
            var userChatDataList = UserDataManger.Instance.GetUserChatDataList();
            for (int i = 0; i < userChatDataList.Count; ++i)
            {
                MessageItem item = null;
                if (i >= _itemList.Count)
                {
                    item  = Instantiate(_chatItemPrefab, _chatContent);
                    _itemList.Add(item);
                }
                else
                {
                    item = _itemList[i];
                }

                var userData = UserDataManger.Instance.GetUserDataByID(userChatDataList[i].UserID);
                item.SetData(
                    userData, 
                    userChatDataList[i].ChatList[^1].Content);
            }

            for (int i = 0; i < _itemList.Count; ++i)
            {
                _itemList[i].gameObject.SetActive(i <= userChatDataList.Count - 1);
            }
        }

        private void OnSendMessageUpdated(OnSendMessageEvent evt)
        {
            LoadChatLog();
        }
    }
}
