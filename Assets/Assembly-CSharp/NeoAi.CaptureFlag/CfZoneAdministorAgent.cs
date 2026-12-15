using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class CfZoneAdministorAgent : Agent, ICfZoneAdministorContext
{
	protected RotateBounds m_boundsCore = default(RotateBounds);

	protected RotateBounds m_boundsRange = default(RotateBounds);

	protected const float s_TreasureHoldCounterGap = 1f;

	protected float m_TreasureHoldCounterGap = 1f;

	protected ICfTreasureContext[] m_TreasuresInScene = null;

	protected BoundBoxCheckResult[] m_TreasureCalArray = null;

	protected List<ICfTreasureContext> m_TreasuresInHand = new List<ICfTreasureContext>();

	protected List<ICfTreasureContext> m_TreasuresNearby = new List<ICfTreasureContext>();

	protected const float s_EnemiesNearbyCounterGap = 1f;

	protected float m_EnemiesNearbyCounterGap = 1f;

	protected IPlayerContext[] m_PlayersInScene = new IPlayerContext[0];

	protected List<IPlayerContext> m_EnemiesNearby = new List<IPlayerContext>();

	protected List<IPlayerContext> m_TeammatesNearby = new List<IPlayerContext>();

	public RotateBounds BoundsCore
	{
		get
		{
			if (this == null)
			{
				return m_boundsCore;
			}
			m_boundsCore.position = base.transform.position;
			m_boundsCore.rotate = base.transform.rotation;
			m_boundsCore.scale = base.transform.lossyScale;
			return m_boundsCore;
		}
	}

	public RotateBounds BoundsRange
	{
		get
		{
			m_boundsRange = BoundsCore;
			m_boundsRange.scale = BoundsCore.scale * RangeScale;
			return m_boundsRange;
		}
	}

	public virtual float RangeScale => 3f;

	protected Transform BaseCampTrans => base.transform;

	public virtual Zone Zone => Zone.None;

	public IEnumerable<ICfTreasureContext> TreasuresInHand => m_TreasuresInHand;

	public IEnumerable<ICfTreasureContext> TreasuresNearby => m_TreasuresNearby;

	public IEnumerable<IPlayerContext> EnemiesNearby => m_EnemiesNearby;

	public IEnumerable<IPlayerContext> TeammatesNearby => m_TeammatesNearby;

	public virtual void OnRefreshScene_Treasures(ICfTreasureContext[] treasures)
	{
		m_TreasuresInScene = treasures;
	}

	public virtual void OnRefreshScene_Players(IPlayerContext[] players)
	{
		m_PlayersInScene = players;
	}

	int ICfZoneAdministorContext.GetConvenientToOwnTreasureCount()
	{
		return m_TreasuresNearby.Count;
	}

	int ICfZoneAdministorContext.GetPossessedAssessment()
	{
		float num = 0f;
		for (int i = 0; i < m_TreasuresInHand.Count; i++)
		{
			num += m_TreasuresInHand[i].Assessment();
		}
		return (int)num;
	}

	bool ICfZoneAdministorContext.IsTreasureHolding(ICfTreasureContext treasure)
	{
		for (int i = 0; i < m_TreasuresInHand.Count; i++)
		{
			ICfTreasureContext cfTreasureContext = m_TreasuresInHand[i];
			if (cfTreasureContext.GetId() == treasure.GetId())
			{
				return true;
			}
		}
		return false;
	}

	bool ICfZoneAdministorContext.IsTreasureNearBy(ICfTreasureContext treasure)
	{
		for (int i = 0; i < m_TreasuresNearby.Count; i++)
		{
			ICfTreasureContext cfTreasureContext = m_TreasuresNearby[i];
			if (cfTreasureContext.GetId() == treasure.GetId())
			{
				return true;
			}
		}
		return false;
	}

	bool ICfZoneAdministorContext.IsEnemy(IPlayerContext player)
	{
		return CfSceneController.GetCampZoneByTeamId(player.GetTeamId()) != Zone;
	}

	public List<ICfTreasureContext> GetTreasuresNearBy()
	{
		return m_TreasuresNearby;
	}

	public List<ICfTreasureContext> GetTreasuresHolding()
	{
		return m_TreasuresInHand;
	}

	public List<IPlayerContext> GetEnemiesNearBy()
	{
		return m_EnemiesNearby;
	}

	public List<IPlayerContext> GetTeammatesNearBy()
	{
		return m_TeammatesNearby;
	}

	Vector3 ICfZoneAdministorContext.GetPosition()
	{
		return BaseCampTrans.position;
	}

	Zone ICfZoneAdministorContext.GetZone()
	{
		return Zone;
	}

	float ICfZoneAdministorContext.InfulenceRange()
	{
		return BoundsRange.MaxExtend;
	}

	protected virtual void Update()
	{
		if (m_TreasureHoldCounterGap > 0f)
		{
			m_TreasureHoldCounterGap -= Time.deltaTime;
			if (m_TreasureHoldCounterGap < 0f)
			{
				m_TreasureHoldCounterGap = 1f;
				HandleCounter_CalculateTreasureHolding();
			}
		}
		if (m_EnemiesNearbyCounterGap > 0f)
		{
			m_EnemiesNearbyCounterGap -= Time.deltaTime;
			if (m_EnemiesNearbyCounterGap < 0f)
			{
				m_EnemiesNearbyCounterGap = 1f;
				HandleCounter_CalculatePlayersNearby();
			}
		}
	}

	protected void HandleCounter_CalculatePlayersNearby()
	{
		m_EnemiesNearby.Clear();
		m_TeammatesNearby.Clear();
		for (int num = m_PlayersInScene.Length - 1; num > -1; num--)
		{
			IPlayerContext playerContext = m_PlayersInScene[num];
			if ((playerContext.GetPosition() - BaseCampTrans.position).magnitude < BoundsRange.MaxExtend * 2f)
			{
				if (((ICfZoneAdministorContext)this).IsEnemy(playerContext))
				{
					m_EnemiesNearby.Add(playerContext);
				}
				else
				{
					m_TeammatesNearby.Add(playerContext);
				}
			}
		}
	}

	protected void HandleCounter_CalculateTreasureHolding()
	{
		if (m_TreasuresInScene == null)
		{
			return;
		}
		if (m_TreasureCalArray == null)
		{
			m_TreasureCalArray = ArrayPool<BoundBoxCheckResult>.Claim(m_TreasuresInScene.Length);
		}
		if (m_TreasureCalArray.Length != m_TreasuresInScene.Length)
		{
			ArrayPool<BoundBoxCheckResult>.Release(ref m_TreasureCalArray);
			m_TreasureCalArray = ArrayPool<BoundBoxCheckResult>.Claim(m_TreasuresInScene.Length);
		}
		m_TreasuresInHand.Clear();
		m_TreasuresNearby.Clear();
		for (int i = 0; i < m_TreasuresInScene.Length; i++)
		{
			ICfTreasureContext cfTreasureContext = m_TreasuresInScene[i];
			if ((double)(cfTreasureContext.GetPosition() - BoundsCore.position).magnitude > 2.0 * (double)BoundsRange.MaxExtend)
			{
				continue;
			}
			if (m_TreasureCalArray.ElementAt(i) == null)
			{
				m_TreasureCalArray[i] = new BoundBoxCheckResult();
			}
			m_TreasureCalArray.ElementAt(i).Init(BoundsCore.position, BoundsCore.rotate, BoundsCore.scale, cfTreasureContext.GetPosition());
			if (m_TreasureCalArray[i].isInSide || m_TreasureCalArray[i].distance < cfTreasureContext.Radius())
			{
				m_TreasuresInHand.Add(m_TreasuresInScene[i]);
				continue;
			}
			m_TreasureCalArray.ElementAt(i).Init(BoundsRange.position, BoundsRange.rotate, BoundsRange.scale, cfTreasureContext.GetPosition());
			if (m_TreasureCalArray[i].isInSide)
			{
				m_TreasuresNearby.Add(m_TreasuresInScene[i]);
			}
		}
	}
}
