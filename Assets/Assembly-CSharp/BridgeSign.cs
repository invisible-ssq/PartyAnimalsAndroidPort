using System.Collections.Generic;
using Knife.DeferredDecals;
using UnityEngine;

public class BridgeSign : MonoBehaviour
{
	public Decal thousandsSide1;

	public Decal hundredsSide1;

	public Decal tensSide1;

	public Decal onesSide1;

	public Decal thousandsSide2;

	public Decal hundredsSide2;

	public Decal tensSide2;

	public Decal onesSide2;

	private static readonly Dictionary<int, Vector2> digitUvDic = new Dictionary<int, Vector2>
	{
		{
			1,
			new Vector2(0f, 0.75f)
		},
		{
			2,
			new Vector2(0.25f, 0.75f)
		},
		{
			3,
			new Vector2(0.5f, 0.75f)
		},
		{
			4,
			new Vector2(0.75f, 0.75f)
		},
		{
			5,
			new Vector2(0f, 0.5f)
		},
		{
			6,
			new Vector2(0.25f, 0.5f)
		},
		{
			7,
			new Vector2(0.5f, 0.5f)
		},
		{
			8,
			new Vector2(0.75f, 0.5f)
		},
		{
			9,
			new Vector2(0f, 0.25f)
		},
		{
			0,
			new Vector2(0.25f, 0.25f)
		}
	};

	public void SetValue(int value)
	{
		Debug.Log($"[BridgeSign] SetValue value:{value}");
		if (value >= 0)
		{
			int num = value / 1000;
			int num2 = (value - num * 1000) / 100;
			int key = (value - num * 1000 - num2 * 100) / 10;
			int key2 = value % 10;
			digitUvDic.TryGetValue(num, out thousandsSide1.UVOffset);
			digitUvDic.TryGetValue(num, out thousandsSide2.UVOffset);
			digitUvDic.TryGetValue(num2, out hundredsSide1.UVOffset);
			digitUvDic.TryGetValue(num2, out hundredsSide2.UVOffset);
			digitUvDic.TryGetValue(key, out tensSide1.UVOffset);
			digitUvDic.TryGetValue(key, out tensSide2.UVOffset);
			digitUvDic.TryGetValue(key2, out onesSide1.UVOffset);
			digitUvDic.TryGetValue(key2, out onesSide2.UVOffset);
		}
	}
}
