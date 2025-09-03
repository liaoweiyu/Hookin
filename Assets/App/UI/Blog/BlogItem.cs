using System.Collections;
using System.Collections.Generic;
using App.IosFunction;
using App.LoadingFunction;
using App.UI.Blog;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Article
{
    public class BlogItem : MonoBehaviour
    {
        [SerializeField] private Image _articalPic;
        [SerializeField] private Image _charHead;
        [SerializeField] private TextMeshProUGUI _description;
        [SerializeField] private TextMeshProUGUI _clapCount;
        [SerializeField] private TextMeshProUGUI _commentCount;
        [SerializeField] private GameObject _reportButtonGo;

        private BlogData _blogData;
        public void SetData(BlogData blogData)
        {
            _blogData = blogData;
            if (!string.IsNullOrEmpty(blogData.BlogPic))
            {
                blogData.LoadBlogPicSprite(_articalPic);
            }

            if (!string.IsNullOrEmpty(blogData.UserData.HeadIcon))
            {
                blogData.UserData.LoadHeadIconSprite(_charHead);
            }

            _description.text = blogData.Description;
            _clapCount.text = blogData.ClapCount.ToString();
            _commentCount.text = blogData.CommentList.Count.ToString();
            //this.gameObject.SetActive(blogData.Blocked == false);
            _reportButtonGo.SetActive(blogData.UserData.ID != UserDataManger.Instance.GetSelfUserData().ID);
        }

        public void OnClickShowDetails()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Dialog,
                "ui/blog/BlogDetailsDialog") as BlogDetailsDialog;
            
            layer.Initialize(_blogData);
        }

        public void OnClickClap()
        {
            UserDataManger.Instance.SendBlogClap(_blogData.ID);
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
                UserDataManger.Instance.BlockBlog(_blogData.ID);
            }
        }
    }
}
