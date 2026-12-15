using System.Collections.Generic;
using Recreate.Scripts.Core.Managers;
using UnityEngine;

public class MovingGround : NetworkBehaviour, GreenBehaviour.IGreenBehaviour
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

	public void AddTerrainResetPositionCallback(ITerrainResetPositionCallbacks callbacks)
	{
		m_TerrainResetPositionCallbackses.Add(callbacks);
	}

	public void RemoveTerrainResetPositionCallback(ITerrainResetPositionCallbacks callbacks)
	{
		m_TerrainResetPositionCallbackses.Remove(callbacks);
	}

	public void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	private void Start()
	{
		m_Rb = GetComponent<Rigidbody>();
		m_SelfTrans = GetComponent<Transform>();
		m_DesPos = m_SelfTrans.position;
	}

	public void GreenEarlyFixedUpdate()
	{
	}

	public void GreenFixedUpdate()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton == null || SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.TeleportCharacters)
		{
			return;
		}
		float num = 1f;
		if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton != null)
		{
			num = SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed;
		}
		m_DesPos += m_SelfTrans.right * (GreenUtility.DeltaTime * movespeed * num);
		m_Rb.MovePosition(m_DesPos);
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
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (!m_IsPosSynced && currentPosX != 0f && terrain1PosX != 0 && terrain2PosX != 0)
			{
				Vector3 position2 = m_SelfTrans.position;
				position2.x = currentPosX;
				m_SelfTrans.position = position2;
				position2 = movingParts[0].position;
				position2.x = 500 * terrain1PosX;
				movingParts[0].localPosition = position2;
				position2 = movingParts[1].position;
				position2.x = 500 * terrain2PosX;
				movingParts[1].localPosition = position2;
				m_IsPosSynced = true;
			}
		}
		else
		{
			currentPosX = m_DesPos.x;
			terrain1PosX = Mathf.RoundToInt(movingParts[0].localPosition.x / 500f);
			terrain2PosX = Mathf.RoundToInt(movingParts[1].localPosition.x / 500f);
		}
	}

	public void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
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
