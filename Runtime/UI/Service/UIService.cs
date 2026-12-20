using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using JetBrains.Lifetimes;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace FPS.UI
{
    public class UIService : IUIService
    {
        private sealed class ActiveWindow
        {
            public UIWindow Window { get; }
            public LifetimeDefinition LifetimeDefinition { get; }

            public ActiveWindow(UIWindow window, LifetimeDefinition lifetimeDefinition)
            {
                Window = window;
                LifetimeDefinition = lifetimeDefinition;
            }
        }

        private readonly Dictionary<Type, ActiveWindow> _activeWindows = new();
        private readonly Dictionary<Type, IResourceLocation> _windowsLocations = new();
        private readonly HashSet<Type> _inProgress = new();

        private UIRoot _root;

        public async UniTask InitAsync()
        {
            var rootAsset = await Addressables.InstantiateAsync(nameof(UIRoot)).Task;
            _root = rootAsset.GetComponent<UIRoot>();

            var locations = await Addressables.LoadResourceLocationsAsync("Window").Task;
            foreach (var location in locations)
            {
                var asset = await Addressables.LoadAssetAsync<GameObject>(location).Task;
                _windowsLocations.Add(asset.GetComponent<UIWindow>().GetType(), location);
                Addressables.Release(asset);
            }

            Addressables.Release(locations);
        }

        public void AddToFrequentUpdateCanvas(Transform element) => element.SetParent(_root.FrequentCanvas, false);

        public UIProjectionResult ProjectWorldPosition(Camera worldCamera, Vector3 worldPosition,
            Camera uiCamera = null)
        {
            var screenPoint = worldCamera.WorldToScreenPoint(worldPosition);
            var hasLocalPoint = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _root.FrequentCanvas, screenPoint, uiCamera, out var localPoint);

            return new UIProjectionResult(screenPoint.z <= 0f, hasLocalPoint, localPoint);
        }

        public async UniTask<T> Show<T>(WindowSwitchType switchType = WindowSwitchType.Fade,
            Transform parent = null) where T : class, IWindow
        {
            return await Show<T>(typeof(T), switchType, parent);
        }

        public async UniTask<T> Show<T>(Type type, WindowSwitchType switchType = WindowSwitchType.Fade,
            Transform parent = null) where T : class, IWindow
        {
            if (_inProgress.Contains(type))
                return null;

            if (_activeWindows.TryGetValue(type, out var activeWindow))
                return activeWindow.Window as T;

            _inProgress.Add(type);
            _root.SwitchBlock(true);

            try
            {
                var go = await Addressables.InstantiateAsync(_windowsLocations[type]).Task;
                var window = go.GetComponent<UIWindow>();
                var lifetimeDefinition = new LifetimeDefinition();

                // Register service cleanup first so window termination handlers run before the instance is released.
                lifetimeDefinition.Lifetime.OnTermination(() =>
                {
                    _activeWindows.Remove(type);
                    Addressables.ReleaseInstance(go);
                });

                _activeWindows.Add(type, new ActiveWindow(window, lifetimeDefinition));
                window.Initialize(lifetimeDefinition.Lifetime,
                    closeType => CloseWindowAsync(type, lifetimeDefinition, window, closeType));

                parent ??= _root.WindowsContainer;
                window.Transform.SetParent(parent, false);
                window.Show(switchType);

                return window as T;
            }
            finally
            {
                _inProgress.Remove(type);
                _root.SwitchBlock(false);
            }
        }

        public bool TryGet<T>(out T window) where T : class, IWindow
        {
            if (_activeWindows.TryGetValue(typeof(T), out var activeWindow))
            {
                window = activeWindow.Window as T;
                return window != null;
            }

            window = null;
            return false;
        }

        private static async UniTask CloseWindowAsync(Type type, LifetimeDefinition lifetimeDefinition,
            UIWindow window, WindowSwitchType switchType)
        {
            try
            {
                await window.PlayCloseAnimation(switchType);
            }
            finally
            {
                lifetimeDefinition.Terminate();
            }
        }
    }
}