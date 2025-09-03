using System;
using System.Collections.Generic;
using App.IosFunction;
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
    public class CreateBlogDialog : FadeLayerContent
    {
        [SerializeField] private TMP_InputField _contentInput;
        [SerializeField] private Image _blogPic;

        private BlogData _blogData;
        private EventSubscriber _eventSubscriber;
        private string _path;
        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnPhotoSelectEvent>(OnOnPhotoSelectEvent);
        }
        
        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        public void Initialize()
        {

        }
        
        private void OnOnPhotoSelectEvent(OnPhotoSelectEvent @event)
        {
            _path = @event.FilePath;
            IOSPhotoManager.Instance.SetTextureToImage(@event.Texture, _blogPic);
            _blogPic.gameObject.SetActive(true);
        }

        public void OnClickSelected()
        {
#if UNITY_EDITOR
            _path = "UNITY_EDITOR";
#else
            IOSPhotoManager.Instance.PickImage();
#endif
        }

        public void OnClickCreateBlog()
        {
            _blogData = new();
            _blogData.UserData = UserDataManger.Instance.GetSelfUserData();
            _blogData.Description = _contentInput.text;
            _blogData.BlogPic = _path;
            _blogData.LocalPic = true;
            _blogData.Tag = 3;
            IOSPhotoManager.Instance.SaveImage(_path);
            UserDataManger.Instance.CreateBlog(_blogData);
            Close();
        }
    }
}
