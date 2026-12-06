using UnityEngine;

namespace FPS.UI
{
	public readonly struct UIProjectionResult
	{
		public bool IsBehindCamera { get; }
		public bool HasLocalPoint { get; }
		public Vector2 LocalPoint { get; }

		public UIProjectionResult(bool isBehindCamera, bool hasLocalPoint, Vector2 localPoint)
		{
			IsBehindCamera = isBehindCamera;
			HasLocalPoint = hasLocalPoint;
			LocalPoint = localPoint;
		}
	}
}