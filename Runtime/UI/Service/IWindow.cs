using UnityEngine;

namespace FPS.UI
{
    public interface IWindow
    {
        void Close();
        RectTransform Transform { get; }
    }
}