using System.Collections;
using System.Collections.Generic;
using App.LoadingFunction;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Video;

namespace App.UI.Call
{
    public class UserItem : MonoBehaviour
    {
        [SerializeField] private RawImage _charPic;
        [SerializeField] private VideoPlayer _videoPlayer;
        [SerializeField] private Image _charHead;
        [SerializeField] private TextMeshProUGUI _charName;
        [SerializeField] private GameObject _callButtonGo;
        [SerializeField] private GameObject _playerBtn;

        private UserData _userData;
        public void SetData(UserData userData, bool init = true)
        {
            _userData = userData;
            // _callButtonGo.SetActive(userData.Cared);
            var headRef = AssetRef.Parse(userData.HeadIcon);
            _charHead.sprite = headRef.Load<Sprite>();
            // var picRef = AssetRef.Parse(userData.CharPic);
            // _charPic.sprite = picRef.Load<Sprite>();

            if (!string.IsNullOrEmpty(userData.Video) && init)
            {
                _videoPlayer.playOnAwake = true;
                _videoPlayer.renderMode = VideoRenderMode.RenderTexture;
                _videoPlayer.prepareCompleted += Prepared;
                RenderTexture renderTexture = new RenderTexture(
                    (int)_videoPlayer.width, (int)_videoPlayer.height, 24, RenderTextureFormat.ARGB32);
                _videoPlayer.targetTexture = renderTexture;
                _charPic.texture = renderTexture;
                _videoPlayer.isLooping = false;

                var clip = Resources.Load<VideoClip>(userData.Video);
                _videoPlayer.clip = clip;
                _videoPlayer.waitForFirstFrame = true;
            }
            
            this.gameObject.SetActive(userData.Blocked == false);
        }
        
        private void Prepared(VideoPlayer source)
        {
            var totalDuration = _videoPlayer.length;
            _charPic.texture = _videoPlayer.texture;
            _videoPlayer.Pause();
            _playerBtn.gameObject.SetActive(true);
        }
        
        void OnDestroy()
        {
            _videoPlayer.prepareCompleted -= Prepared;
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

        public void OnClickCare()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Popup,
                "ui/common/CareUserDialog") as CareUserDialog;
            
            layer.Initialize(_userData);
        }

        public void OnClickShowUserDetails()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/call/UserDetailsDialog") as UserDetailsDialog;
            
            layer.Initialize(_userData);
        }

        public void OnClickCall()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/call/CallUserDialog") as CallUserDialog;
            
            layer.Initialize(_userData);
            OnClickStop();
        }

        public void OnClickChat()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/call/ChatUserDialog") as ChatUserDialog;
            
            layer.Initialize(_userData);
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
            }
        }
    }
}
