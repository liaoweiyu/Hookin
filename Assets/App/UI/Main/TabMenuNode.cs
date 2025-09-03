using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Button = HEDev.UI.Button;

namespace App.UI.Common
{
    public class TabMenuNode : MonoBehaviour
    {
        private UnityAction<int> _callBack;
        private List<GameObject> _selectList = new();

        private void Awake()
        {
            _selectList.Clear();
            int count = transform.childCount;
            for (int i = 0; i < count; ++i)
            {
                var tr = transform.GetChild(i);
                var button = tr.gameObject.GetComponent<Button>();
                int index = i;
                button.AddClick(()=>
                {
                    OnSelect(index);
                });
                _selectList.Add(tr.Find("Select").gameObject);
            }
        }

        public void Init(UnityAction<int> callBack)
        {
            _callBack = callBack;
        }

        public void SelectIndex(int index)
        {
            OnSelect(index);
        }

        private void OnSelect(int index)
        {
            for (int i = 0; i < _selectList.Count; ++i)
            {
                _selectList[i].SetActive(i == index);
            }
            _callBack?.Invoke(index);
        }
    }
}