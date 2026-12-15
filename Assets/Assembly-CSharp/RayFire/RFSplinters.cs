using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFSplinters
{
	public AxisType axis = AxisType.YGreen;

	public int amount = 30;

	[Range(0f, 1f)]
	public float strength = 0.7f;

	[Range(0f, 1f)]
	public float centerBias = 0f;

	public int Amount
	{
		get
		{
			if (amount < 2)
			{
				return 2;
			}
			if (amount > 20000)
			{
				return 2;
			}
			return amount;
		}
	}
}
