
using Cysharp.Threading.Tasks;
using HEDev.AssetBundles;
using HEDev.UI.Layer;
using UnityEngine;
using UnityEngine.SceneManagement;
using App.UI.HtmlFunction;
using PushFunction;
using UI.Login;

namespace App.LoadingFunction
{
    public class ApplicationInitializer : MonoBehaviour
    {
        [SerializeField] private string _assetBundleCode;
        [SerializeField] private string _enterSceneName;

        private LoginPanel _loadingLayer;

        private void Start()
        {
            Application.targetFrameRate = 60;
            Input.multiTouchEnabled = false;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = new System.Globalization.CultureInfo("en-US");

#if ENABLE_GM
            DG.Tweening.DOTween.Init(false, false, DG.Tweening.LogBehaviour.Default);
            Debug.unityLogger.logEnabled = true;
            HEDev.CSVConfig.ConfigBase.ErrorLogger = error => Debug.unityLogger.Log(LogType.Error, error);
#endif
            AssetBundleManager.Instance.Init(
                AssetBundleUpdateProcessor.VersionFileRelativePath,
                _assetBundleCode);

            LayerManager.Instance.CreateLayer(
                (int)LayerTag.Loading,
                new DefaultLayerController());
            PushManager.Instance.TriggerTokenRequest();
            LayerManager.Instance.AddLayerLoader((path, layer) =>
            {
                path.ResolveAssetPath(out var bundle, out var asset);
                var prefab = AssetBundleManager.Instance.LoadAsset<GameObject>(bundle, asset);
                Debug.Assert(prefab, $"add layer error:{path}");
                var go = GameObject.Instantiate(
                    prefab,
                    layer.Root,
                    false);
                go.name = prefab.name;
                return go;
            });

            _loadingLayer = LayerManager.Instance.LoadContent(
                LayerTag.Main,
                "ui/loading/LoadingLayer") as LoginPanel;
            ApplicationLoader.StartLoading(FinishLoading);
        }

        private async void FinishLoading()
        {
            await SceneManager.LoadSceneAsync(_enterSceneName);

            //等待修复
            //UserDataManger.Instance.AddCoinCount(4000);
            //---------
            HtmlViewManager.Instance.OnLoginFailed += (_) =>
            {
                //等待修复
                // if (UserDataManger.Instance.CheckHasAccount())
                //     MainLayer.Create();
                // else
                //     _loadingLayer?.ShowLogin();
                //---------
            };
            if (HtmlViewManager.Instance.Logining)
            {
                var _ = HtmlViewManager.Instance.UploadCoroutine();
            }
            else
                HtmlViewManager.Instance.OnLoginFailed?.Invoke("Login failed, please try again.");
        }
    }

}
