using UnityEngine;

namespace GreenEffect;

public class ClampedCurveAttribute : PropertyAttribute
{
	public Rect rect;

	public ClampedCurveAttribute(Rect range)
	{
		rect = range;
	}

	public ClampedCurveAttribute()
	{
		rect = new Rect(0f, 0f, 1f, 1f);
	}

	public ClampedCurveAttribute(float x, float y, float width, float height)
	{
		rect = new Rect(x, y, width, height);
	}
}
