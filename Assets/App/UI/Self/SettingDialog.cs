using App.LoadingFunction;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Loading;
using HEDev.UI.Layer;

namespace App.UI.Self
{
    public class SettingDialog : FadeLayerContent
    {

        public void OnClickPrivacy()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Popup,
                "ui/self/ContentDialog") as ContentDialog;

            layer.InitializePrivacy();
        }

        public void OnClickUserAgreement()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Popup,
                "ui/self/ContentDialog") as ContentDialog;

            layer.InitializeUserAgreement();
        }

        public void OnClickFeedback()
        {
            var layer = LayerManager.Instance.LoadContent(
                LayerTag.Popup,
                "ui/self/FeedbackDialog") as FeedbackDialog;
        }

        public void OnClickDeleteAccount()
        {
            PlayerPrefs.DeleteAll();
            UserDataManger.Instance.ClearAccountData();
            var _loadingLayer = LayerManager.Instance.LoadContent(
                LayerTag.Main,
                "ui/loading/LoadingLayer") as LoadingLayer;
            _loadingLayer.ShowLogin();

            Close();
        }

    }
}
