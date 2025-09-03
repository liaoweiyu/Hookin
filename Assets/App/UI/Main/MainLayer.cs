using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;

namespace App.UI.Main
{
    public class MainLayer : FadeLayerContent
    {
        [SerializeField] private Transform navigatorRoot;
        [SerializeField] private Transform _panelRoot;
        [SerializeField] private TabMenuNode _tabMenuNode;

        private EventSubscriber _eventSubscriber;
        private int _currentIndex = 0;

        void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _tabMenuNode.Init(OnSelectTab);
        }

        void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        private void OnSelectTab(int index)
        {
            if (_currentIndex == index)
                return;

            if (_currentIndex >= 0)
            {
                _panelRoot.GetChild(_currentIndex).gameObject.SetActive(false);
            }

            _currentIndex = index;
            _panelRoot.GetChild(index).gameObject.SetActive(true);
        }

        public static void Create()
        {
            LayerManager.Instance.LoadContent(
                LayerTag.Main,
                "ui/main/MainLayer");
        }
    }

    public enum MainPanelType
    {
        None = 0,
        Main = 1,
        Video = 2,
        Match = 3,
        Message = 4,
        UserInfo = 5,
    }
}
