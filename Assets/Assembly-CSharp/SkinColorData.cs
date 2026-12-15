using System.Text;
using UnityEngine;

public class SkinColorData
{
	public string skinName;

	public int colorIndex;

	public bool isSolo;

	public string skinColorName;

	public GameObject skinColorGo;

	public Sprite sprite;

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[skinName:{0}", skinName);
		stringBuilder.AppendFormat(", colorIndex:{0}", colorIndex);
		stringBuilder.AppendFormat(", isSolo:{0}", isSolo);
		stringBuilder.AppendFormat(", skinColorName:{0}]", skinColorName);
		return stringBuilder.ToString();
	}
}
