using UnityEngine;

namespace NeoAi;

public class TaserAgent : WeaponAgent
{
	public Transform secondGrabTranform;

	protected TaserAgent()
	{
		m_Desc = new WeaponDescriptor();
	}

	protected override void Awake()
	{
		base.Awake();
		m_Desc.Range = 8f;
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
