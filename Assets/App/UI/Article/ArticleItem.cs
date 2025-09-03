using System.Collections;
using System.Collections.Generic;
using App.LoadingFunction;
using App.UI.Call;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Article
{
    public class ArticleItem : MonoBehaviour
    {
        [SerializeField] private Image _articalPic;
        [SerializeField] private TextMeshProUGUI _score;
        [SerializeField] private GameObject _cared;

        private ArticleData _articleData;
        public void SetData(ArticleData articleData)
        {
            _articleData = articleData;
            var picRef = AssetRef.Parse(articleData.ArticlePic);
            _articalPic.sprite = picRef.Load<Sprite>();
            _score.text = (articleData.Score / (float)10).ToString("0.0");
            _cared.SetActive(articleData.Cared);
        }

        public void OnClickShowDetails()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/article/ArticleDetailsDialog") as ArticleDetailsDialog;
            
            layer.Initialize(_articleData);
        }

        public void OnClickCared()
        {
            UserDataManger.Instance.CaredArticle(_articleData);
        }

        public void Refresh()
        {
            SetData(_articleData);
        }
    }
}
