using System;
using UnityEngine;

namespace NeoAi;

public class AkAgent : WeaponAgent
{
	protected DrawSphereAtPos[] m_Drawables;

	protected AkAgent()
	{
		m_Desc = new WeaponDescriptor();
	}

	protected override void Awake()
	{
		base.Awake();
		m_Desc.Range = 8f;
		m_Drawables = base.transform.GetComponentsInChildren<DrawSphereAtPos>();
	}

	public override Vector3 GetTowards()
	{
		DrawSphereAtPos[] componentsInChildren = GetComponentsInChildren<DrawSphereAtPos>();
		if (componentsInChildren.Length < 2)
		{
			throw new Exception("Ak Wrong Grab Pos");
		}
		return (componentsInChildren[0].transform.position - componentsInChildren[1].transform.position).normalized;
	}

	public override Vector3 GetPosition()
	{
		if (m_Drawables != null && m_Drawables.Length == 2)
		{
			return m_Drawables[0].transform.position * 0.6f + m_Drawables[1].transform.position * 0.4f;
		}
		return base.GetPosition();
	}
}
