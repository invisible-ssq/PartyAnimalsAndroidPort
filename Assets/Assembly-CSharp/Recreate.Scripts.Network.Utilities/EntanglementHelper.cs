using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class EntanglementHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	public Transform mate;

	public bool isDominatorOnServer;

	private Rigidbody m_MyRb;

	private Rigidbody m_MateRb;

	private Transform m_Self;

	public void Awake()
	{
		if (!BoltNetwork.isRunning)
		{
			Object.Destroy(this);
			return;
		}
		if (mate == null)
		{
			Debug.LogErrorFormat("[EntanglementHelper](Awake) mate is not set on {0}", base.name);
			Object.Destroy(this);
			return;
		}
		m_MyRb = GetComponent<Rigidbody>();
		m_MateRb = mate.GetComponent<Rigidbody>();
		m_Self = base.transform;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (m_MyRb != null)
			{
				m_MyRb.isKinematic = true;
			}
			if (m_MateRb != null)
			{
				m_MateRb.isKinematic = true;
			}
		}
		else if (isDominatorOnServer)
		{
			if (m_MateRb != null)
			{
				m_MateRb.isKinematic = true;
			}
		}
		else if (m_MyRb != null)
		{
			m_MyRb.isKinematic = true;
		}
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			if (isDominatorOnServer)
			{
				MoveMateToMe();
			}
			else
			{
				MoveToMate();
			}
		}
		else if (isDominatorOnServer)
		{
			MoveToMate();
		}
		else
		{
			MoveMateToMe();
		}
	}

	private void MoveMateToMe()
	{
		if (m_MateRb != null)
		{
			m_MateRb.MovePosition(m_Self.position);
			m_MateRb.MoveRotation(m_Self.rotation);
		}
		else
		{
			mate.position = m_Self.position;
			mate.rotation = m_Self.rotation;
		}
	}

	private void MoveToMate()
	{
		if (m_MyRb != null)
		{
			m_MyRb.MovePosition(m_Self.position);
			m_MyRb.MoveRotation(m_Self.rotation);
		}
		else
		{
			m_Self.position = mate.position;
			m_Self.rotation = mate.rotation;
		}
	}
}
