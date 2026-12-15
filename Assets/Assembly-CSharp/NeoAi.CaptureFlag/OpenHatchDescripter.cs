using UnityEngine;

namespace NeoAi.CaptureFlag;

public class OpenHatchDescripter : iDescriptor
{
	private Quaternion m_Rotation;

	private Vector3 m_Position;

	private Vector3 m_Right;

	private bool m_IsInCoolDown;

	public Quaternion rotation
	{
		get
		{
			return m_Rotation;
		}
		set
		{
			m_Rotation = value;
		}
	}

	public Vector3 position
	{
		get
		{
			return m_Position;
		}
		set
		{
			m_Position = value;
		}
	}

	public Vector3 pullDirection
	{
		get
		{
			return m_Right;
		}
		set
		{
			m_Right = value;
		}
	}

	public bool isInCoolDown
	{
		get
		{
			return m_IsInCoolDown;
		}
		set
		{
			m_IsInCoolDown = value;
		}
	}
}
