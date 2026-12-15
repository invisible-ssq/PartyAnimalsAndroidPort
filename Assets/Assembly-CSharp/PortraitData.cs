using UnityEngine;

public class PortraitData
{
	public string shortCode;

	public string name;

	public int getWay = -1;

	public Sprite sprite;

	public override string ToString()
	{
		return $"shortCode:{shortCode}, name:{name}, getWay:{getWay}";
	}
}
