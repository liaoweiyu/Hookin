using System;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;

namespace App.UI.Call
{
    public class CallUserDialog : FadeLayerContent
    {
        [SerializeField] private Image _charPic;
        [SerializeField] private Image _charHead;
        [SerializeField] private Transform _callingIcon;
        
        private UserData _userData;
        private float _maxCallingTime = 30;
        private float _timer = 0;
        private bool _startTimer = false;

        private float _iconTimer = 0;
        private void Update()
        {
            UpdateCallingIcon();
            if (!_startTimer)
                return;
            
            _timer += Time.deltaTime;
            if (_timer >= _maxCallingTime)
            {
                _timer = 0;
                _startTimer = false;
                Close();
            }
        }

        private void UpdateCallingIcon()
        {
            if (_iconTimer >= 0.1f)
            {
                _iconTimer = 0;
                _callingIcon.Rotate(Vector3.forward, -30);
            }
            else
            {
                _iconTimer += Time.deltaTime;
            }
        }

        public void Initialize(UserData userData)
        {
            _userData = userData;
            var headRef = AssetRef.Parse(userData.HeadIcon);
            _charHead.sprite = headRef.Load<Sprite>();
            var picRef = AssetRef.Parse(userData.CharPic);
            _charPic.sprite = picRef.Load<Sprite>();
            
            _timer = 0;
            _startTimer = true;
        }
        public void OnClickCancel()
        {
            Close();
        }
    }
}
