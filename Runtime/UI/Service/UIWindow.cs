using System;
using Cysharp.Threading.Tasks;
using JetBrains.Lifetimes;
using UnityEngine;

namespace FPS.UI
{
    [RequireComponent(typeof(CanvasGroup), typeof(RectTransform))]
    public abstract class UIWindow : MonoBehaviour, IWindow
    {
        [SerializeField, Get] private RectTransform cachedTransform;
        [SerializeField, Get] private CanvasGroup canvasGroup;

        private Func<WindowSwitchType, UniTask> _closeWindow;

        protected Lifetime Lifetime { get; private set; }
        public RectTransform Transform => cachedTransform;

        internal void Initialize(Lifetime lifetime, Func<WindowSwitchType, UniTask> closeWindow)
        {
            Lifetime = lifetime;
            _closeWindow = closeWindow;
            OnLifetimeCreated();
        }

        internal void Show(WindowSwitchType switchType)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            BeforeShow();
            gameObject.SetActive(true);
        }

        public UniTask Close(WindowSwitchType switchType = WindowSwitchType.BounceWithFade)
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            return _closeWindow?.Invoke(switchType) ?? UniTask.CompletedTask;
        }

        internal UniTask PlayCloseAnimation(WindowSwitchType switchType) => OnClose(switchType);

        protected void OnValidate()
        {
            var windowTypeName = GetType().Name;
            if (gameObject.name != windowTypeName)
                gameObject.name = windowTypeName;
        }

        protected virtual void OnLifetimeCreated()
        {
        }

        protected virtual void BeforeShow()
        {
        }

        protected virtual UniTask OnClose(WindowSwitchType switchType) => UniTask.CompletedTask;
    }
}