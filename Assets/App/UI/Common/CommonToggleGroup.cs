using System;
using HEDev.AssetBundles;
using HEDev.UI.Layer;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Button = HEDev.UI.Button;

namespace App.UI.Common
{
    public class CommonToggleGroup : MonoBehaviour
    {
        [SerializeField] private Transform _toggleNode;

        private int _lastSelectIndex = -1;
        public void Initialize(int index)
        {
            InitToggleGroup();
            OnSelectToggle(index);
        }

        private void InitToggleGroup()
        {
            var childCount = _toggleNode.childCount;
            for (int i = 0; i < childCount; ++i)
            {
                var go = _toggleNode.GetChild(i).gameObject;
                var button = go.GetComponent<Button>();
                int index = i;
                button.AddClick(() =>
                {
                    OnSelectToggle(index);
                });
            }
        }

        private void OnSelectToggle(int index)
        {
            if (_lastSelectIndex ==  index)
                return;

            if (_lastSelectIndex >= 0)
            {
                var tr = _toggleNode.GetChild(_lastSelectIndex);
                tr.Find("Select").gameObject.SetActive(false);
            }
            
            _lastSelectIndex = index;
            _toggleNode.GetChild(_lastSelectIndex).Find("Select").gameObject.SetActive(true);
        }
        
        public int GetToggleIndex() => _lastSelectIndex;

        public string GetToggleContent()
        {
            var index = Mathf.Max(_lastSelectIndex, 0);
            var text = _toggleNode.GetChild(index).Find("Result").GetComponent<TextMeshProUGUI>();
            return text.text;
        }
    }
}
