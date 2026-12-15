using UnityEngine;

namespace NeoAi;

public class CrossBowAgent : WeaponAgent
{
	public Transform secondGrabTranform;

	protected CrossBowAgent()
	{
		m_Desc = new WeaponDescriptor();
	}

	protected override void Awake()
	{
		base.Awake();
		m_Desc.Range = 12f;
	}

	public override Vector3 GetTowards()
	{
		return (secondGrabTranform.position - firstGrabTranform.position).normalized;
	}

	public override Vector3 GetPosition()
	{
		return firstGrabTranform.position * 0.6f + secondGrabTranform.position * 0.4f;
	}
}
