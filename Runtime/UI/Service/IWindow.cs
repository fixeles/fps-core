using Cysharp.Threading.Tasks;
using UnityEngine;

namespace FPS.UI
{
    public interface IWindow
    {
        UniTask Close(WindowSwitchType switchType = WindowSwitchType.BounceWithFade);
        RectTransform Transform { get; }
    }
}