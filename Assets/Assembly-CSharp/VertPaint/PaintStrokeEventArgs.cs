using System;
using UnityEngine;

namespace VertPaint;

public class PaintStrokeEventArgs : EventArgs
{
	public RaycastHit BrushRaycastHit { get; protected set; }

	public DateTime PaintTime { get; protected set; }

	public PaintStrokeEventArgs(RaycastHit brushRaycastHit, DateTime paintTime)
	{
		BrushRaycastHit = brushRaycastHit;
		PaintTime = paintTime;
	}
}
