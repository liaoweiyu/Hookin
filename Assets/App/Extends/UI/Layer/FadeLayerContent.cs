using HEDev.UI.Layer;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace HEDev.UI.Layer
{
    public class FadeLayerContent : LayerContent
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        // private static readonly Subject<GameObject> _onOpenSubject = new();
        // public static IObservable<GameObject> OnOpenObservable => _onOpenSubject;
        // private static readonly Subject<GameObject> _onCloseSubject = new();
        // public static IObservable<GameObject> OnCloseObservable => _onCloseSubject;

        public override void OnShown()
        {
            // AudioManager.PlaySound("UI_Open");
            gameObject.SetActive(true);
            if (_canvasGroup)
                _canvasGroup.DOFade(0, 0.4f).From();
        }

        public override void OnClose()
        {
            // _onCloseSubject.OnNext(gameObject);
            if (_canvasGroup)
            {
                _canvasGroup.DOFade(0, 0.2f).OnComplete(() => Destroy(gameObject));
            }
        }
    }
}