using UnityEngine;

namespace FPS.UI
{
    public class UIRoot : MonoBehaviour
    {
        [SerializeField] private RectTransform windowsContainer;
        [SerializeField] private RectTransform frequentCanvas;
        [SerializeField] private GameObject block;
        
        
        public Transform WindowsContainer => windowsContainer;

        public void SwitchBlock(bool isActive)
        {
            block.SetActive(isActive);
        }
        
        public void AddToFrequentUpdateCanvas(Transform element) => element.SetParent(frequentCanvas, false);
    }
}