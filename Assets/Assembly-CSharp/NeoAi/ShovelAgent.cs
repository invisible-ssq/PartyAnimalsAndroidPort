using UnityEngine;

namespace NeoAi;

public class ShovelAgent : WeaponAgent
{
	public Transform secondGrabTranform;

	protected ShovelAgent()
	{
		m_Desc = new WeaponDescriptor();
	}

	protected override void Awake()
	{
		base.Awake();
		m_Desc.Range = 6f;
	}

	public override Vector3 GetTowards()
	{
		return (firstGrabTranform.position - secondGrabTranform.position).normalized;
	}

	public override Vector3 GetPosition()
	{
		return firstGrabTranform.position * 0.6f + secondGrabTranform.position * 0.4f;
	}
}
