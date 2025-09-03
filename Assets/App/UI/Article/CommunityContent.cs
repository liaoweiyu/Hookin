using System;
using System.Collections.Generic;
using System.Linq;
using App.LoadingFunction;
using App.UI.Blog;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using TMPro;
using UnityEngine.UI;

namespace App.UI.Article
{
    public class CommunityContent : MonoBehaviour
    {
        [SerializeField] private Transform _content;
        [SerializeField] private TabMenuNode _tabMenuNode;
        [SerializeField] private BlogItem _blogItemPrefab;
        [SerializeField] private Transform _userNode;
        [SerializeField] private GameObject _userItemPrefab;
        
        
        private List<BlogItem> _blogItemList = new ();
        private int _currentIndex = -1;
        private EventSubscriber _eventSubscriber;
        private void Awake()
        {
            _tabMenuNode.Init(OnSelectTab);
            LoadUserList();
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnBlogDataUpdatedEvent>(OnBlogDataUpdated);
            _eventSubscriber.Subscribe<OnSendBlogCommentEvent>(OnBlogCommentUpdated);
        }
        
        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        private void LoadUserList()
        {
            var selfUserData = UserDataManger.Instance.GetSelfUserData();
            var blogDataList = UserDataManger.Instance.GetBlogDataList()
                .Select(b => b)
                .Where(b => b.UserData.ID != selfUserData.ID)
                .ToList();
            for (int i = 0; i < blogDataList.Count; ++i)
            {
                GameObject item = Instantiate(_userItemPrefab, _userNode);
                item.SetActive(true);
                Image head =  item.GetComponent<Image>();
                TextMeshProUGUI name = item.transform.Find("Name").GetComponent<TextMeshProUGUI>();
                name.text = blogDataList[i].UserData.Name;
                var headRef = AssetRef.Parse(blogDataList[i].UserData.HeadIcon);
                head.sprite = headRef.Load<Sprite>();
            }
        }

        private void OnBlogDataUpdated(OnBlogDataUpdatedEvent evt)
        {
            LoadBlogItemList();
        }

        private void OnBlogCommentUpdated(OnSendBlogCommentEvent evt)
        {
            LoadBlogItemList();
        }

        private void OnEnable()
        {
            _tabMenuNode.SelectIndex(0);
        }

        private void LoadBlogItemList()
        {
            var blogDataList = UserDataManger.Instance.GetBlogDataList()
                .Select(b => b)
                .Where(b => b.Blocked == false)
                .ToList();
            
            for (int i = 0; i < blogDataList.Count; ++i)
            {
                BlogItem item = null;
                if (i >= _blogItemList.Count)
                {
                    item  = Instantiate(_blogItemPrefab, _content);
                    _blogItemList.Add(item);
                }
                else
                {
                    item = _blogItemList[i];
                }
                
                item.SetData(blogDataList[i]);
            }
            
            for (int i = 0; i < _blogItemList.Count; ++i)
            {
                _blogItemList[i].gameObject.SetActive(i <= blogDataList.Count - 1);
            }
        }
        
        private void OnSelectTab(int index)
        {
            if (_currentIndex == index)
                return;
            
            _currentIndex = index;
            LoadBlogItemList();
        }

        public void OnClickCreateBlog()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/blog/CreateBlogDialog") as CreateBlogDialog;
            
            layer.Initialize();
        }
    }

}
