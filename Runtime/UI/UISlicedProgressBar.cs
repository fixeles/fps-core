using TMPro;
using UnityEngine;

namespace FPS.UI
{
	public class UISlicedProgressBar : MonoBehaviour
	{
		[SerializeField] private TMP_Text label;
		[SerializeField] private RectTransform filler;
		[SerializeField, Range(0f, 0.5f)] private float inset = 0.03f;

		public RectTransform Parent
		{
			set => transform.SetParent(value, false);
		}

		public string Text
		{
			set => label.text = value;
		}

		public float FillAmount
		{
			set
			{
				if (filler == null || filler.parent is not RectTransform barRect)
					return;

				value = Mathf.Clamp(value, 0f, 1f);
				var barWidth = barRect.rect.width;
				var actualInset = barWidth * inset;
				var fillWidth = (barWidth - actualInset * 2f) * value;
				filler.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, actualInset, fillWidth);
			}
		}
	}
}