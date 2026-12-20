using System;
using Lifetime = JetBrains.Lifetimes.Lifetime;
using UnityEngine;

namespace FPS.UI
{
    [RequireComponent(typeof(CanvasGroup), typeof(RectTransform))]
    public abstract class UIWindow : MonoBehaviour, IWindow
    {
        [SerializeField, Get] private RectTransform cachedTransform;
        [SerializeField, Get] private CanvasGroup canvasGroup;

        private Action _closeWindow;

        protected Lifetime Lifetime { get; private set; }
        public RectTransform Transform => cachedTransform;

        internal void Initialize(Lifetime lifetime, Action closeWindow)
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

        public void Close()
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            _closeWindow?.Invoke();
        }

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
    }
}