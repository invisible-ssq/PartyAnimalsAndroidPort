using System;
using UnityEngine;

[Serializable]
public class PowerUpFXParameters
{
	public float powerUpTime = 1f;

	public AnimationCurve powerUpAniCurve;

	public float headBillboardSize = 2f;

	public Vector3 headBillboardPosition = new Vector3(0f, 0f, 0.35f);

	public bool hasExtraHeadBillboard;

	public float extraHeadBillboardSize = 2f;

	public Vector3 extraHeadBillboardPosition;

	public float chestBillboardSize = 2f;

	public float hipBillboardSize = 2f;

	public float tailBillboardSize = 1.5f;

	public Vector3 tailBillboardPosition;
}
