using System;
using System.Collections.Generic;
using System.Linq;
using App.Config;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using TMPro;

namespace App.UI.Self
{
    public class RechargeDialog : FadeLayerContent
    {
        [SerializeField] private TextMeshProUGUI _coinCount;
        [SerializeField] private Transform _Content;
        [SerializeField] private RechargeItem _rechargeItemprefab;

        private List<RechargeItem> _itemList = new();
        private EventSubscriber _eventSubscriber;

        private void Awake()
        {
            _eventSubscriber = new EventSubscriber();
            _eventSubscriber.Subscribe<OnCoinCountUpdatedEvent>(OnCoinCountUpdated);
        }

        private void OnDestroy()
        {
            _eventSubscriber.Dispose();
        }

        private void OnCoinCountUpdated(OnCoinCountUpdatedEvent e)
        {
            _coinCount.text = UserDataManger.Instance.GetCoinCount().ToString();
        }

        public void Initialize()
        {
            _coinCount.text = UserDataManger.Instance.GetCoinCount().ToString();
            LoadRechargeList();
        }

        private void LoadRechargeList()
        {
            var configList = ConfigManager.Instance.GetConfig<InappConfigTable>().Rows.Values.ToList();
            for (int i = 0; i < configList.Count; ++i)
            {
                var item = Instantiate(_rechargeItemprefab, _Content);
                item.SetData(configList[i]);
                _itemList.Add(item);
            }
        }
        
    }
}
