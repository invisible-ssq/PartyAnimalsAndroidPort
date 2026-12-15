using UnityEngine;

public class BridgeSignController : MonoBehaviour, MovingGround.ITerrainResetPositionCallbacks
{
	public Transform terrain1Trans;

	public Transform terrain2Trans;

	public int initSignIndex = 40;

	public int distanceOffset = 200;

	public int signCountPerTerrain = 5;

	public BridgeSignGenerator bridgeSignGenerator1;

	public BridgeSignGenerator bridgeSignGenerator2;

	private MovingGround m_MovingGround;

	private float m_SignIntervalPosX;

	private int m_NextStartIndex = 0;

	private int nextStartIndex
	{
		get
		{
			return m_NextStartIndex;
		}
		set
		{
			if (m_NextStartIndex != value)
			{
				m_NextStartIndex = value;
			}
		}
	}

	private void Awake()
	{
		m_MovingGround = GetComponent<MovingGround>();
		m_MovingGround.AddTerrainResetPositionCallback(this);
		nextStartIndex = initSignIndex;
		m_SignIntervalPosX = 1000 / signCountPerTerrain;
		InitBridgeSignGenerator(bridgeSignGenerator1);
		nextStartIndex -= signCountPerTerrain;
		InitBridgeSignGenerator(bridgeSignGenerator2);
		nextStartIndex -= signCountPerTerrain;
	}

	private void OnDestroy()
	{
		if (m_MovingGround != null)
		{
			m_MovingGround.RemoveTerrainResetPositionCallback(this);
		}
	}

	private void InitBridgeSignGenerator(BridgeSignGenerator bridgeSignGenerator)
	{
		bridgeSignGenerator.signIntervalPosX = m_SignIntervalPosX;
		bridgeSignGenerator.distanceOffset = distanceOffset;
		bridgeSignGenerator.signCountPerTerrain = signCountPerTerrain;
		bridgeSignGenerator.nextStartIndex = nextStartIndex;
	}

	void MovingGround.ITerrainResetPositionCallbacks.OnTerrainResetPosition(Transform terrainTrans)
	{
		if (terrainTrans == terrain1Trans)
		{
			bridgeSignGenerator1.nextStartIndex = nextStartIndex;
			nextStartIndex -= signCountPerTerrain;
		}
		else if (terrainTrans == terrain2Trans)
		{
			bridgeSignGenerator2.nextStartIndex = nextStartIndex;
			nextStartIndex -= signCountPerTerrain;
		}
	}
}
