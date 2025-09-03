using System;
using System.Collections.Generic;
using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

namespace App.UI.AI
{
    public class CreateActivityResultDialog : FadeLayerContent
    {
        [SerializeField] private Transform _groupNode;
        [SerializeField] private GameObject _saveButtonGo;

        private UnityAction _callBack;
        private Dictionary<int, List<string>> _results = new Dictionary<int, List<string>>()
        {
            [0]  = new List<string>()
            {
                "Working day",
                "Weekend",
                "Holiday",
            },
            [1]  = new List<string>()
            {
                "Competition",
                "Socializing",
                "Train",
            },
            [2]  = new List<string>()
            {
                "Beginner",
                "Intermediate",
                "Advanced",
            },
            [3]  = new List<string>()
            {
                "local",
                "50km",
                "100km",
            },
        };
        public void Initialize(List<string> result, UnityAction callback)
        {
            _callBack  = callback;
            var childCount = _groupNode.childCount;
            for (int i = 0; i < childCount; ++i)
            {
                var text = _groupNode.GetChild(i).Find("Bg/Text").GetComponent<TextMeshProUGUI>();
                text.text = result[i];
            }
            _saveButtonGo.SetActive(true);
        }

        public void ShowResult()
        {
            for (int i = 0; i < 4; ++i)
            {
                var value = Mathf.Max(UserDataManger.Instance.GetAIActivityToggleIndex(i), 0);
                var content = _results[i][value];
                var text = _groupNode.GetChild(i).Find("Bg/Text").GetComponent<TextMeshProUGUI>();
                text.text = content;
            }
            _saveButtonGo.SetActive(false);
        }

        public void OnClickSave()
        {
            Close();
            _callBack?.Invoke();
        }

    }
}
