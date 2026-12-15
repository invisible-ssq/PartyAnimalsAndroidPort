using UnityEngine;

namespace NeoAi;

public class NavPathDescriptor : iDescriptor
{
	private AgentId m_LocalId = default(AgentId);

	private Vector3 m_TargetPos;

	private Vector3 m_NextFramePos;

	private Vector3 m_MoveStickX;

	private Vector3 m_MoveStickY;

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

	public Vector3 TargetPos
	{
		get
		{
			return m_TargetPos;
		}
		set
		{
			m_TargetPos = value;
		}
	}

	public Vector3 NextFramePos
	{
		get
		{
			return m_NextFramePos;
		}
		set
		{
			m_NextFramePos = value;
		}
	}

	public Vector3 MoveStickX
	{
		get
		{
			return m_MoveStickX;
		}
		set
		{
			m_MoveStickX = value;
		}
	}

	public Vector3 MoveStickY
	{
		get
		{
			return m_MoveStickY;
		}
		set
		{
			m_MoveStickY = value;
		}
	}
}
