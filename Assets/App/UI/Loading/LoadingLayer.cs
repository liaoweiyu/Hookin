using App.LoadingFunction;
using HEDev.UI.Layer;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using System.Text.RegularExpressions;
using App.UI.Common;
using DG.Tweening;
using App.UI.Main;

namespace App.UI.Loading
{
    public class LoadingLayer : LayerContent
    {
        [SerializeField] private Image _progress;
        [SerializeField] private TextMeshProUGUI _value;
        [SerializeField] private TextMeshProUGUI _info;
        [SerializeField] private Image _loadingNode;
        [SerializeField] private GameObject _loginNode;
        [SerializeField] private GameObject _signNode;
        [SerializeField] private TMP_InputField _emailInput;
        [SerializeField] private TMP_InputField _passwordsInput;
        [SerializeField] private GameObject _selectNode;

        private bool _select = false;

        private const string EmailPattern = 
        @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";

        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return false;

            // 使用Regex进行匹配
            return Regex.IsMatch(email, EmailPattern, RegexOptions.IgnoreCase);
        }

        private void Awake()
        {
            _loadingNode.gameObject.SetActive(true);
            _loginNode.SetActive(false);
            _selectNode.SetActive(_select);

            _loadingNode.color = new Color(1, 1, 1, 0);
            _loadingNode.DOFade(1, 1)
           .SetDelay(1f) // 延迟1秒
           .SetLoops(-1, LoopType.Yoyo);
        }

        public void OnClickSignup()
        {
            _signNode.SetActive(true);
        }

        public void OnClickSelect()
        {
            _select = !_select;
            _selectNode.SetActive(_select);
        }

        public void OnClickBack()
        {
            _signNode.SetActive(false);
        }

        public void OnClickConfirm()
        {
            if (_select == false)
            {
                CommonMessageTip.Create("Please check the user agreement");
                return;
            }

            if (IsValidEmail(_emailInput.text) == false)
            {
                CommonMessageTip.Create("Email is not valid");
                return;
            }
            
            if (_passwordsInput.text.Length <= 4)
            {
                CommonMessageTip.Create("Password is too short");
                return;
            }

            UserDataManger.Instance.SaveUserLoginInfo(_emailInput.text,  _passwordsInput.text);
            LayerManager.Instance.GetLayerController((int)LayerTag.Loading)?.CloseAll();
            MainLayer.Create();
        }

        public void ShowLogin()
        {
            _loadingNode.gameObject.SetActive(false);
            _loginNode.SetActive(true);
        }

        void Start()
        {
            LoadingManager.Instance.Progress
               .Subscribe(OnLoadingProgressUpdated)
               .AddTo(this);
            LoadingManager.Instance.Info
                .Subscribe(OnLoadingInfoUpdated)
                .AddTo(this);
        }

        void OnEnable()
        {
            _info.text = "Loading...";
            _value.text = "0.0%";
        }

        private void OnLoadingProgressUpdated(float progress)
        {
            var positionX = progress * 460 - 230;
            _progress.transform.localPosition = new Vector3(positionX, -124, 0);
            _value.text = $"{progress:P2}";
        }

        private void OnLoadingInfoUpdated(string info)
        {
            _info.text = info;
        }

        public static void Create()
        {
            LayerManager.Instance.LoadContent(
                LayerTag.Main,
                "ui/loading/LoadingLayer");
        }
    }
}
