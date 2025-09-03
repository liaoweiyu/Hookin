using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace App.UI.Common
{
    public class AutoMoveItem : MonoBehaviour
    {
        private RectTransform _rectTransform;
        [SerializeField]private float _speed = 10;
        void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        // Update is called once per frame
        void Update()
        {
            if (_rectTransform.anchoredPosition.x < -_rectTransform.rect.width)
            {
                _rectTransform.anchoredPosition = new Vector2(750, _rectTransform.anchoredPosition.y);
            }
            
            _rectTransform.anchoredPosition += _speed * Time.deltaTime * Vector2.left;
        }
    }
}
