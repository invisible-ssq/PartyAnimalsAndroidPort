using System;
using UnityEngine;

namespace NeoAi;

public class ShotGunAgent : WeaponAgent
{
	protected BoxCollider[] m_Colliders;

	protected ShotGunAgent()
	{
		m_Desc = new WeaponDescriptor();
	}

	protected override void Awake()
	{
		base.Awake();
		m_Desc.Range = 4f;
		m_Colliders = base.transform.GetComponents<BoxCollider>();
	}

	public override Vector3 GetTowards()
	{
		if (m_Colliders.Length != 2)
		{
			throw new Exception("ShotGun Wrong Grab Pos");
		}
		return (m_Colliders[0].transform.position - m_Colliders[1].transform.position).normalized;
	}

	public override Vector3 GetPosition()
	{
		return base.GetPosition();
	}
}
