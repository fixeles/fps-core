using TMPro;
using UnityEngine;

namespace FPS.UI
{
	public class UISlicedProgressBar : MonoBehaviour
	{
		[SerializeField] private TMP_Text label;
		[SerializeField] private RectTransform filler;

		private Vector2 _initialOffsetMin;
		private Vector2 _initialOffsetMax;

		public RectTransform Parent
		{
			set => transform.SetParent(value, false);
		}

		public string Text
		{
			set => label.text = value;
		}

		private void Awake()
		{
			_initialOffsetMin = filler.offsetMin;
			_initialOffsetMax = filler.offsetMax;
		}

		public float FillAmount
		{
			set
			{
				var barRect = (RectTransform)filler.parent;
				value = Mathf.Clamp01(value);
				var collapsedRightOffset = _initialOffsetMin.x - barRect.rect.width;
				var rightOffset = Mathf.Lerp(collapsedRightOffset, _initialOffsetMax.x, value);
				filler.offsetMin = _initialOffsetMin;
				filler.offsetMax = new Vector2(rightOffset, _initialOffsetMax.y);
			}
		}
	}
}