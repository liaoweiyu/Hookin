using System;
using System.Collections;
using System.Collections.Generic;
using HEDev.UI;
using HEDev.UI.Layer;
using UnityEngine;

namespace UI.Hall
{
    public class HallPanel : FadeLayerContent
    {
        public Transform TabMenuNode;
        public Button CreateButton;
        
        private List<GameObject> _tabMenuSelectList = new();
        private int _currentSelectIndex = -1;
        private void Awake()
        {
            InitTabMenu();
        }

        private void InitTabMenu()
        {
            var childCount = TabMenuNode.childCount;
            for (int i = 0; i < childCount; ++i)
            {
                int index = i;
                var tr = TabMenuNode.GetChild(i);
                var button = tr.GetComponent<Button>();
                button.AddClick(() =>
                {
                    OnSelectTabMenu(index);
                });
                
                _tabMenuSelectList.Add(tr.Find("Select").gameObject);
            }
        }

        private void OnSelectTabMenu(int index)
        {
            if (_currentSelectIndex == index)
                return;

            if (_currentSelectIndex >= 0)
            {
                _tabMenuSelectList[_currentSelectIndex].SetActive(false);
            }
            _currentSelectIndex = index;
            _tabMenuSelectList[_currentSelectIndex].SetActive(true);
            ShowContent();
        }

        private void ShowContent()
        {
            switch (_currentSelectIndex)
            {
                case 0:
                {
                    
                }break;
                case 1:
                {
                    
                }break;
                case 2:
                {
                    
                }break;
                case 3:
                {
                    
                }break;
            }
        }
    }
}

