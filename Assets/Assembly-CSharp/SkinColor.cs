using UnityEngine;

public class SkinColor
{
	public Color color1 { get; private set; }

	public Color color2 { get; private set; }

	public Color color3 { get; private set; }

	public static implicit operator Color(SkinColor cc)
	{
		return cc?.color1 ?? Color.black;
	}

	public static implicit operator SkinColor(Color color)
	{
		return new SkinColor(color, color, color);
	}

	public SkinColor(Color color1, Color color2, Color color3)
	{
		this.color1 = color1;
		this.color2 = color2;
		this.color3 = color3;
	}
}
