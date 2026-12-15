using System.Collections.Generic;
using UnityEngine;

public class FakeMovingGround : CustomBehaviour
{
	public interface ITerrainResetPositionCallbacks
	{
		void OnTerrainResetPosition(Transform terrainTrans);
	}

	private HashSet<ITerrainResetPositionCallbacks> m_TerrainResetPositionCallbackses = new HashSet<ITerrainResetPositionCallbacks>();

	public List<Transform> movingParts = new List<Transform>();

	public float movespeed = 20f;

	public float startposition;

	public float targetposition;

	private const float kLoopPosX = 1000f;

	private Rigidbody m_Rb;

	private Transform m_SelfTrans;

	private bool m_IsPosSynced = false;

	[SyncField]
	public float currentPosX;

	[SyncField]
	public int terrain1PosX;

	[SyncField]
	public int terrain2PosX;

	private Vector3 m_DesPos;

	public bool useTransform = false;

	public void AddTerrainResetPositionCallback(ITerrainResetPositionCallbacks callbacks)
	{
		m_TerrainResetPositionCallbackses.Add(callbacks);
	}

	public void RemoveTerrainResetPositionCallback(ITerrainResetPositionCallbacks callbacks)
	{
		m_TerrainResetPositionCallbackses.Remove(callbacks);
	}

	private void Start()
	{
		m_Rb = GetComponent<Rigidbody>();
		m_SelfTrans = GetComponent<Transform>();
		m_DesPos = m_SelfTrans.position;
	}

	public override void CustomFixedUpdate()
	{
		Vector3 vector = m_SelfTrans.right * (0.01f * movespeed);
		m_DesPos += vector;
		if (useTransform)
		{
			m_Rb.MovePosition(base.transform.position + vector);
		}
		else
		{
			m_Rb.MovePosition(m_DesPos);
		}
		if (m_DesPos.x > 1000f)
		{
			m_DesPos -= new Vector3(2000f, 0f, 0f);
			m_SelfTrans.position -= new Vector3(2000f, 0f, 0f);
			for (int i = 0; i < movingParts.Count; i++)
			{
				Transform terrainTrans = movingParts[i];
				Vector3 offset = new Vector3(2000f, 0f, 0f);
				OffsetTerrainPos(terrainTrans, offset);
			}
		}
		for (int j = 0; j < movingParts.Count; j++)
		{
			Transform transform = movingParts[j];
			if (!(transform.position.x > targetposition))
			{
				continue;
			}
			Vector3 position = transform.position;
			position.x -= targetposition - startposition;
			SetTerrainNewPos(transform, position);
			foreach (ITerrainResetPositionCallbacks terrainResetPositionCallbackse in m_TerrainResetPositionCallbackses)
			{
				terrainResetPositionCallbackse.OnTerrainResetPosition(transform);
			}
		}
	}

	public void OnDestroy()
	{
		m_TerrainResetPositionCallbackses.Clear();
	}

	private static void SetTerrainNewPos(Transform terrainTrans, Vector3 newPos)
	{
		Terrain component = terrainTrans.GetComponent<Terrain>();
		if (component != null)
		{
			component.enabled = false;
		}
		TerrainCollider component2 = terrainTrans.GetComponent<TerrainCollider>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		terrainTrans.position = newPos;
		if (component != null)
		{
			component.enabled = true;
		}
		if (component2 != null)
		{
			component2.enabled = true;
		}
	}

	private static void OffsetTerrainPos(Transform terrainTrans, Vector3 offset)
	{
		Vector3 newPos = terrainTrans.position + offset;
		SetTerrainNewPos(terrainTrans, newPos);
	}
}
