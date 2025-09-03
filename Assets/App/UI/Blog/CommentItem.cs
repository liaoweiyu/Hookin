using System.Collections;
using System.Collections.Generic;
using App.LoadingFunction;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace App.UI.Blog
{
    public class CommentItem : MonoBehaviour
    {
        [SerializeField] private Image _charHead;
        [SerializeField] private TextMeshProUGUI _charName;
        [SerializeField] private TextMeshProUGUI _comment;

        private CommentData _commentData;
        public void SetData(CommentData commentData)
        {
            _commentData = commentData;
            var headRef = AssetRef.Parse(commentData.HeadIcon);
            _charHead.sprite = headRef.Load<Sprite>();
            _charName.text = commentData.Name;
            _comment.text = commentData.Content;
        }

    }
}
