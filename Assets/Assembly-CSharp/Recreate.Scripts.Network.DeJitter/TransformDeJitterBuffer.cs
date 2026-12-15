using System.Collections.Generic;
using UnityEngine;

namespace Recreate.Scripts.Network.DeJitter;

public class TransformDeJitterBuffer
{
	private static readonly DejitterManager DeJitterManager = DejitterManager.Singleton;

	private KeyValuePair<int, float> m_PacketStep;

	private int m_PacketCount;

	private readonly Queue<Vector3> m_PositionQueue;

	private readonly Queue<Quaternion> m_RotationQueue;

	private Vector3 m_NewPosition;

	private Vector3 m_OldPosition;

	private Quaternion m_NewRotation;

	private Quaternion m_OldRotation;

	private readonly string m_GameObjectName;

	private bool m_BeforeFirstMove;

	public Vector3 position { get; private set; }

	public Quaternion rotation { get; private set; }

	public TransformDeJitterBuffer(Vector3 initPosition, Quaternion initRotation, string gameObjectName)
	{
		m_OldPosition = initPosition;
		m_NewPosition = initPosition;
		m_OldRotation = initRotation;
		m_NewRotation = initRotation;
		m_PositionQueue = new Queue<Vector3>();
		m_RotationQueue = new Queue<Quaternion>();
		m_GameObjectName = gameObjectName;
		position = new Vector3(10000f, 10000f, 10000f);
		rotation = Quaternion.identity;
		m_BeforeFirstMove = true;
	}

	public void CalcValueInFixedUpdate(Vector3 position, Quaternion rotation)
	{
		if (DeJitterManager.bufTargetSize == 0f)
		{
			this.position = position;
			this.rotation = rotation;
			return;
		}
		if (DeJitterManager.interpolationCount > 0)
		{
			m_PositionQueue.Enqueue(m_NewPosition);
			m_RotationQueue.Enqueue(m_NewRotation);
			bool flag = ShouldTeleport(m_NewPosition, position);
			float t = 1f;
			for (int i = 1; i < DeJitterManager.interpolationCount; i++)
			{
				if (!flag)
				{
					t = (float)i / (float)DeJitterManager.interpolationCount;
				}
				m_PositionQueue.Enqueue(Vector3.Lerp(m_NewPosition, position, t));
				m_RotationQueue.Enqueue(Quaternion.Slerp(m_NewRotation, rotation, t));
			}
			m_NewPosition = position;
			m_NewRotation = rotation;
		}
		if (!m_BeforeFirstMove || !((float)m_PositionQueue.Count < DeJitterManager.bufTargetSize))
		{
			m_BeforeFirstMove = false;
			float num = (float)m_PositionQueue.Count - DeJitterManager.bufTargetSize;
			if (num < 0f)
			{
				num = 0f;
			}
			while (num >= 1f && m_PositionQueue.Count > 0)
			{
				m_OldPosition = m_PositionQueue.Dequeue();
				m_OldRotation = m_RotationQueue.Dequeue();
				num -= 1f;
			}
			this.position = m_OldPosition;
			this.rotation = m_OldRotation;
			if (m_PositionQueue.Count > 0 && !ShouldTeleport(m_OldPosition, m_PositionQueue.Peek()))
			{
				this.position = Vector3.Lerp(m_OldPosition, m_PositionQueue.Peek(), num);
				this.rotation = Quaternion.Slerp(m_OldRotation, m_RotationQueue.Peek(), num);
			}
		}
	}

	private bool ShouldTeleport(Vector3 a, Vector3 b)
	{
		Vector3 vector = new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
		return Vector3.SqrMagnitude(vector) > 4f;
	}
}
