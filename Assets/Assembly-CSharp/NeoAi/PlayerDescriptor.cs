using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeoAi;

public class PlayerDescriptor : iDescriptor, IEquatable<PlayerDescriptor>
{
	private AgentId m_LocalId = default(AgentId);

	private int m_TeamId = 0;

	private Vector3 m_Positiion = Vector3.zero;

	private Vector3 m_Forward = Vector3.zero;

	public Vector3 m_Velocity = Vector3.zero;

	private float m_StopDistanceToTarget = 1f;

	private bool m_IsAlive = false;

	private float m_Hp;

	private float m_HpMax;

	private float m_Power;

	private float m_PowerMax;

	private float m_ActionRadius;

	private bool m_UnderAttack;

	private float m_SteeringScore;

	private List<AgentId> m_ActionGroup;

	private int m_KillNum;

	private int m_KillIndex;

	private bool m_IsJump = false;

	private bool m_IsKick = false;

	private bool m_IsGrabbed = false;

	private bool m_IsGrabbing = false;

	private bool m_IsPunch = false;

	private bool m_IsHeadPunch = false;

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

	public int TeamId
	{
		get
		{
			return m_TeamId;
		}
		set
		{
			m_TeamId = value;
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

	public Vector3 Forward
	{
		get
		{
			return m_Forward;
		}
		set
		{
			m_Forward = value;
		}
	}

	public Vector3 Velocity
	{
		get
		{
			return m_Velocity;
		}
		set
		{
			m_Velocity = value;
		}
	}

	public float StopDistanceToTarget
	{
		get
		{
			return m_StopDistanceToTarget;
		}
		set
		{
			m_StopDistanceToTarget = value;
		}
	}

	public bool isAlive
	{
		get
		{
			return m_IsAlive;
		}
		set
		{
			m_IsAlive = value;
		}
	}

	public float Hp
	{
		get
		{
			return m_Hp;
		}
		set
		{
			m_Hp = value;
		}
	}

	public float HpMax
	{
		get
		{
			return m_HpMax;
		}
		set
		{
			m_HpMax = value;
		}
	}

	public float Power
	{
		get
		{
			return m_Power;
		}
		set
		{
			m_Power = value;
		}
	}

	public float PowerMax
	{
		get
		{
			return m_PowerMax;
		}
		set
		{
			m_PowerMax = value;
		}
	}

	public float ActionRadius
	{
		get
		{
			return m_ActionRadius;
		}
		set
		{
			m_ActionRadius = value;
		}
	}

	public bool UnderAttack
	{
		get
		{
			return m_UnderAttack;
		}
		set
		{
			m_UnderAttack = value;
		}
	}

	public float SteeringScore
	{
		get
		{
			return m_SteeringScore;
		}
		set
		{
			m_SteeringScore = value;
		}
	}

	public List<AgentId> ActionGroup
	{
		get
		{
			return m_ActionGroup;
		}
		set
		{
			m_ActionGroup = value;
		}
	}

	public int KillNum
	{
		get
		{
			return m_KillNum;
		}
		set
		{
			m_KillNum = value;
		}
	}

	public int KillIndex
	{
		get
		{
			return m_KillIndex;
		}
		set
		{
			m_KillIndex = value;
		}
	}

	public bool isJump
	{
		get
		{
			return m_IsJump;
		}
		set
		{
			m_IsJump = value;
		}
	}

	public bool isKick
	{
		get
		{
			return m_IsKick;
		}
		set
		{
			m_IsKick = value;
		}
	}

	public bool isGrabbed
	{
		get
		{
			return m_IsGrabbed;
		}
		set
		{
			m_IsGrabbed = value;
		}
	}

	public bool isGrabbing
	{
		get
		{
			return m_IsGrabbing;
		}
		set
		{
			m_IsGrabbing = value;
		}
	}

	public bool isPunch
	{
		get
		{
			return m_IsPunch;
		}
		set
		{
			m_IsPunch = value;
		}
	}

	public bool isHeadbutt
	{
		get
		{
			return m_IsHeadPunch;
		}
		set
		{
			m_IsHeadPunch = value;
		}
	}

	public override int GetHashCode()
	{
		return m_LocalId.Id;
	}

	bool IEquatable<PlayerDescriptor>.Equals(PlayerDescriptor other)
	{
		return Equals(other);
	}

	public bool Equals(PlayerDescriptor other)
	{
		return other != null && other.Id == Id;
	}

	public void SyncTransform(Vector3 position, Vector3 forward, Vector3 velocity)
	{
		Position = position;
		Forward = forward;
		Velocity = velocity;
	}

	public void SyncStates(bool isAlive, bool isJump, bool isPunch, bool isGrabbed, bool isGrabbing, bool isHeadPunch, bool isKick, float power, float powerMax, float hp, float hpMax)
	{
		m_IsAlive = isAlive;
		m_IsJump = isJump;
		m_IsGrabbed = isGrabbed;
		m_IsGrabbing = isGrabbing;
		m_IsKick = isKick;
		m_IsPunch = isPunch;
		m_IsHeadPunch = isHeadPunch;
		m_Power = power;
		m_PowerMax = powerMax;
		m_Hp = hp;
		m_HpMax = hpMax;
	}
}
