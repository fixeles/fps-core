using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace FPS.UI
{
    public interface IUIService
    {
        UIProjectionResult ProjectWorldPosition(Camera worldCamera, Vector3 worldPosition, Camera uiCamera = null);

        UniTask<T> Show<T>(WindowSwitchType switchType = WindowSwitchType.Fade,
            Transform parent = null) where T : class, IWindow;

        UniTask<T> Show<T>(Type type,
            WindowSwitchType switchType = WindowSwitchType.Fade,
            Transform parent = null) where T : class, IWindow;

        bool TryGet<T>(out T window) where T : class, IWindow;
        void AddToFrequentUpdateCanvas(Transform element);
    }
}