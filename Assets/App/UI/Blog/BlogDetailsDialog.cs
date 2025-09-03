using System;
using System.Collections.Generic;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Blog
{
    public class BlogDetailsDialog : FadeLayerContent
    {
        [SerializeField] private Image _charHead;
        [SerializeField] private Image _blogPic;
        [SerializeField] private TextMeshProUGUI _charName;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private Transform _Content;
        [SerializeField] private CommentItem _commentItemprefab;
        [SerializeField] private TMP_InputField _commentInput;
        [SerializeField] private GameObject _reportButtonGo;

        private BlogData _blogData;
        private List<CommentItem> _itemList = new();
        private EventSubscriber _eventSubscriber;

        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnSendBlogCommentEvent>(OnSendBlogCommentEvent);
        }
        
        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        public void Initialize(BlogData blogData)
        {
            _blogData = blogData;
            var picRef = AssetRef.Parse(blogData.BlogPic);
            _blogPic.sprite = picRef.Load<Sprite>();
            var headRef = AssetRef.Parse(blogData.UserData.HeadIcon);
            _charHead.sprite = headRef.Load<Sprite>();
            _charName.text = blogData.UserData.Name;
            _description.text = blogData.Description;
            _reportButtonGo.SetActive(blogData.UserData.ID != UserDataManger.Instance.GetSelfUserData().ID);
            LoadComments();
        }

        private void LoadComments()
        {
            for (int i = 0; i < _blogData.CommentList.Count; ++i)
            {
                var item = Instantiate(_commentItemprefab, _Content);
                item.SetData(_blogData.CommentList[i]);
                _itemList.Add(item);
            }
        }

        public void OnClickComment()
        {
            if (string.IsNullOrEmpty(_commentInput.text))
            {
                return;
            }
            
            UserDataManger.Instance.SendBlogComment(_blogData.ID, _commentInput.text);
            _commentInput.text = "";
        }

        private void OnSendBlogCommentEvent(OnSendBlogCommentEvent evt)
        {
            var item = Instantiate(_commentItemprefab, _Content);
            item.SetData(evt.CommentData);
            _itemList.Add(item);
        }
        
        public void OnClickReport()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Popup,
                "ui/common/CommonReportDialog") as CommonReportDialog;
            
            layer.Initialize(OnReportResult);
        }

        private void OnReportResult(int result)
        {
            if (result == 1)
            {
                UserDataManger.Instance.BlockBlog(_blogData.ID);
                Close();
            }
        }
    }
}
