using System;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Video;

namespace App.UI.Call
{
    public class UserDetailsDialog : FadeLayerContent
    {
        [SerializeField] private Image _charPic;
        [SerializeField] private TabMenuNode _toggleGroup;
        [SerializeField] private TextMeshProUGUI _followers;
        [SerializeField] private TextMeshProUGUI _following;
        [SerializeField] private TextMeshProUGUI _charName;
        [SerializeField] private TextMeshProUGUI _introduce;
        [SerializeField] private GameObject _empty;
        [SerializeField] private GameObject _videoNode;
        [SerializeField] private RawImage _videoPic;
        [SerializeField] private VideoPlayer _videoPlayer;
        [SerializeField] private GameObject _playerBtn;
        
        private UserData _userData;

        public void Initialize(UserData userData)
        {
            _userData = userData;
            _userData.LoadHeadIconSprite(_charPic);
            _introduce.text = userData.Introduction;
            _followers.text = userData.Follower.ToString();
            _following.text = userData.Following.ToString();
            _charName.text = userData.Name;
            _toggleGroup.Init(OnSelectTab);
            _toggleGroup.SelectIndex(1);
        }

        private void OnSelectTab(int index)
        {
            _empty.SetActive(index == 0);
            _videoNode.SetActive(index == 1);
            if (index == 1)
            {
                _videoPlayer.playOnAwake = true;
                _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
                _videoPlayer.prepareCompleted += Prepared;
                RenderTexture renderTexture = new RenderTexture(
                    (int)_videoPlayer.width, (int)_videoPlayer.height, 24, RenderTextureFormat.ARGB32);
                _videoPlayer.targetTexture = renderTexture;
                _videoPic.texture = renderTexture;
                _videoPlayer.isLooping = false;

                var clip = Resources.Load<VideoClip>(_userData.Video);
                _videoPlayer.clip = clip;
                _videoPlayer.waitForFirstFrame = true;
            }
        }
        
        private void Prepared(VideoPlayer source)
        {
            _videoPic.texture = _videoPlayer.texture;
            _videoPlayer.Pause();
            _playerBtn.gameObject.SetActive(true);
        }
        
        public void OnClickPlay()
        {
            _videoPlayer.Play();
            _playerBtn.gameObject.SetActive(false);
        }

        public void OnClickStop()
        {
            _videoPlayer.Pause();
            _playerBtn.gameObject.SetActive(true);
        }
        
        public void OnClickChat()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/call/ChatUserDialog") as ChatUserDialog;
            
            layer.Initialize(_userData);
            OnClickStop();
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
                UserDataManger.Instance.BlockUser(_userData.ID);
                Close();
            }
        }
        
        void OnDestroy()
        {
            _videoPlayer.prepareCompleted -= Prepared;
        }
    }
}
