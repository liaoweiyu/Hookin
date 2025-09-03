using System;
using System.Collections.Generic;
using App.LoadingFunction;
using App.UI.AI;
using App.UI.Article;
using App.UI.Call;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;

namespace App.UI.Main
{
    public class TennisContent : MonoBehaviour
    {
        [SerializeField] private ArticleItem _articleItemPrefab;
        [SerializeField] private Transform _articleContent;

        private List<ArticleItem> _articleItemList = new ();
        private EventSubscriber _eventSubscriber;
        private void Awake()
        {
            LoadArticleDataList();
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnArticleDataUpdatedEvent>(OnArticleDataUpdated);
        }
        
        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        private void OnArticleDataUpdated(OnArticleDataUpdatedEvent evt)
        {
            if (_articleItemList.Count > 0)
            {
                foreach (var item in _articleItemList)
                {
                    item.Refresh();
                }
            }
        }

        public void OnClickCreateAIPlan()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/ai/CreatePlanDialog") as CreatePlanDialog;
            
            layer.Initialize();
        }

        public void OnClickCreateActivity()
        {
            var value = UserDataManger.Instance.GetAIActivityToggleIndex(0);
            if (value >= 0)
            {
                var resultLayer = LayerManager.Instance.LoadContent(
                    LayerTag.Dialog,
                    "ui/ai/CreateActivityResultDialog") as CreateActivityResultDialog;
                
                resultLayer.ShowResult();
                return;
            }
            
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/ai/CreateActivityDialog") as CreateActivityDialog;
            
            layer.Initialize();
        }

        public void OnClickCreateAIChat()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/ai/AIChatDialog") as AIChatDialog;
            
            layer.Initialize(UserDataManger.Instance.GetSelfUserData());
        }

        private void LoadArticleDataList()
        {
            var articleDataList = UserDataManger.Instance.GetArticleDataList();
            for (int i = 0; i < articleDataList.Count; ++i)
            {
                var item =  Instantiate(_articleItemPrefab, _articleContent);
                item.SetData(articleDataList[i]);
                _articleItemList.Add(item);
            }
        }
    }

}
