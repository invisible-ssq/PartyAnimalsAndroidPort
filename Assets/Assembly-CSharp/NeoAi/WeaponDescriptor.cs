using System;
using UnityEngine;

namespace NeoAi;

public class WeaponDescriptor : iDescriptor, IEquatable<WeaponDescriptor>
{
	private AgentId m_LocalId = default(AgentId);

	private Vector3 m_Positiion = Vector3.zero;

	private float m_Range = 1f;

	private PlayerDescriptor m_Owner = null;

	public AgentId Id
	{
		get
		{
			return m_LocalId;
		}
		set
		{
			m_LocalId = value;
		}
	}

	public Vector3 Position
	{
		get
		{
			return m_Positiion;
		}
		set
		{
			m_Positiion = value;
		}
	}

	public float Range
	{
		get
		{
			return m_Range;
		}
		set
		{
			m_Range = value;
		}
	}

	public PlayerDescriptor Owner
	{
		get
		{
			return m_Owner;
		}
		set
		{
			m_Owner = value;
		}
	}

	public override int GetHashCode()
	{
		return m_LocalId.Id;
	}

	bool IEquatable<WeaponDescriptor>.Equals(WeaponDescriptor other)
	{
		return Equals(other);
	}

	public bool Equals(WeaponDescriptor other)
	{
		return other != null && other.Id == Id;
	}
}
