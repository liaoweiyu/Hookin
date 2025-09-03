using System;
using System.Collections.Generic;
using System.Linq;
using App.Config;
using App.IosFunction;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Self
{
    public class UserInfoDialog : FadeLayerContent
    {
        [SerializeField] private TMP_InputField _nameInput;
        [SerializeField] private TMP_InputField _introductionInput;
        [SerializeField] private Image _charHead;
        
        private UserData _userData;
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
            _userData = UserDataManger.Instance.GetSelfUserData();
            _nameInput.text = _userData.Name;
            _introductionInput.text = _userData.Introduction;
            if (string.IsNullOrEmpty(_userData.HeadIcon))
            {
                _charHead.gameObject.SetActive(false);
            }
            else
            {
                _userData.LoadHeadIconSprite(_charHead);
            }
        }
        
        private void OnOnPhotoSelectEvent(OnPhotoSelectEvent @event)
        {
            _path = @event.FilePath;
            IOSPhotoManager.Instance.SetTextureToImage(@event.Texture, _charHead);
            _charHead.gameObject.SetActive(true);
        }

        public void OnClickSelected()
        {
#if UNITY_EDITOR
            _path = "UNITY_EDITOR";
#else
            IOSPhotoManager.Instance.PickImage();
#endif
        }

        public void OnClickSaveInfo()
        {
            _userData.Name = _nameInput.text;
            _userData.Introduction = _introductionInput.text;
            IOSPhotoManager.Instance.SaveImage(_path);
            UserDataManger.Instance.SaveSelfUserData();
            CommonMessageTip.Create("Save Success!");
            Close();
        }
    }
}
