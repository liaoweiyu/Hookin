using System;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Call
{
    public class ArticleDetailsDialog : FadeLayerContent
    {
        [SerializeField] private Image _articlePic;
        [SerializeField] private TextMeshProUGUI _title;
        [SerializeField] private TextMeshProUGUI _content;
        [SerializeField] private TextMeshProUGUI _score;
        [SerializeField] private GameObject _cared;

        private ArticleData _articleData;
        private EventSubscriber _eventSubscriber;
        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnArticleDataUpdatedEvent>(OnArticleDataUpdated);
        }
        
        private void OnArticleDataUpdated(OnArticleDataUpdatedEvent evt)
        {
            Initialize(evt.ArticleData);
        }

        public void Initialize(ArticleData articleData)
        {
            _articleData = articleData;
            var picRef = AssetRef.Parse(articleData.ArticlePic);
            _articlePic.sprite = picRef.Load<Sprite>();
            _title.text = _articleData.Title;
            _content.text = _articleData.Content;
            _score.text = (_articleData.Score / (float)10).ToString("0.0");
            _cared.SetActive(_articleData.Cared);
        }

        public void OnClickCollect()
        {
            UserDataManger.Instance.CaredArticle(_articleData);
        }

        public void OnClickScore()
        {
            
        }

        private void OnDestroy()
        {
            _eventSubscriber?.Dispose();
        }
    }
}
