using System;
using System.Collections.Generic;
using System.Linq;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;

namespace App.UI.Call
{
    public class CallContent : MonoBehaviour
    {
        [SerializeField] private Transform _userContent;
        [SerializeField] private UserItem _itemPrefab;

        private List<UserItem> _itemList = new();
        private EventSubscriber _eventSubscriber;
        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnCaredUserEvent>(OnUserDataUpdated);
        }

        void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        private void OnEnable()
        {
            LoadUserDataList();
        }

        private void OnUserDataUpdated(OnCaredUserEvent evt)
        {
            LoadUserDataList(false);
        }
        
        private void LoadUserDataList(bool init = true)
        {
            var userDataList = UserDataManger.Instance.GetUserDataList();
            
            for (int i = 0; i < userDataList.Count; ++i)
            {
                UserItem item = null;
                if (i >= _itemList.Count)
                {
                    item = Instantiate(_itemPrefab, _userContent);
                    _itemList.Add(item);
                }
                else
                {
                    item = _itemList[i];
                }
                item.SetData(userDataList[i], init);
            }
        }
    }

}
