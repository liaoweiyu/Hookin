using System.Linq;
using App.LoadingFunction;
using App.UI.Call;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace App.UI.Self
{
    public class SelfContent : MonoBehaviour
    {
        [SerializeField] private Image _charHead;
        [SerializeField] private TextMeshProUGUI _followers;
        [SerializeField] private TextMeshProUGUI _following;
        [SerializeField] private TextMeshProUGUI _coinCount;
        [SerializeField] private Transform _content;
        [SerializeField] private GameObject _empty;
        [SerializeField] private TextMeshProUGUI _introduce;

        private UserData _userData;
        private EventSubscriber _eventSubscriber;
        private void OnEnable()
        {
            LoadBaseInfo();
        }
        
        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnSelfUserDataUpdatedEvent>(OnSelfUserDataUpdated);
            _eventSubscriber.Subscribe<OnCoinCountUpdatedEvent>(OnCoinCountUpdated);
        }
        
        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }
        
        private void OnCoinCountUpdated(OnCoinCountUpdatedEvent e)
        {
            _coinCount.text = UserDataManger.Instance.GetCoinCount().ToString();
        }

        private void OnSelfUserDataUpdated(OnSelfUserDataUpdatedEvent evt)
        {
            LoadBaseInfo();
        }

        private void LoadBaseInfo()
        {
            var selfData = UserDataManger.Instance.GetSelfUserData();
            _userData = selfData;
            if (_userData == null)
                return;
            _userData.LoadHeadIconSprite(_charHead);
            
            var userDataList = UserDataManger.Instance.GetUserDataList();
            var followersCount = userDataList.Count(u => u.Cared);
            _followers.text = followersCount.ToString();
            _coinCount.text = UserDataManger.Instance.GetCoinCount().ToString();
            if (string.IsNullOrEmpty(selfData.Introduction))
            {
                _empty.SetActive(true);
            }
            else
            {
                _introduce.text = selfData.Introduction;
                _empty.SetActive(false);
            }
        }

        public void OnClickRecharge()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/self/RechargeDialog") as RechargeDialog;
            
            layer.Initialize();
        }

        public void OnClickSetting()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/self/SettingDialog") as SettingDialog;
        }

        public void OnClickSetInfo()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/self/UserInfoDialog") as UserInfoDialog;
            
            layer.Initialize();
        }
        
        public void OnClickMessage()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/call/ChatMessageDialog") as ChatMessageDialog;
        }
    }

}
