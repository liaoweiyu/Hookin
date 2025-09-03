using App.LoadingFunction;
using HEDev.EventSystem;
using HEDev.UI.Layer;
using UnityEngine;
using App.UI.Common;
using HEDev.UI.Layer;

namespace App.UI.Common
{
    public class CareUserDialog : FadeLayerContent
    {
        private UserData _userData;
        public void Initialize(UserData userData)
        {
            _userData = userData;
        }
        
        public void OnClickCare()
        {
            UserDataManger.Instance.CareUser(_userData.ID);
            Close();
        }

        public void OnClickCancel()
        {
            Close();
        }
    }
}
