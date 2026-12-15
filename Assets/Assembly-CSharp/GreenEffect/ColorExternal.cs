using UnityEngine;

namespace GreenEffect;

public static class ColorExternal
{
	public static Color ToColor(this float value)
	{
		return new Color(value, value, value, value);
	}

	public static Color mul(this Color color, float intensity)
	{
		return new Color(color.r * intensity, color.g * intensity, color.b * intensity, Mathf.Clamp01(color.a * intensity));
	}
}
