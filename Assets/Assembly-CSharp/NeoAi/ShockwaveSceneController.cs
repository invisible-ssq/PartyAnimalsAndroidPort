using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NeoAi;

public class ShockwaveSceneController : AiSceneController, IShockWaveScene
{
	protected class Velocity
	{
		public Vector3 val;

		public Vector3 prePos;

		public double timeStamp;
	}

	protected Dictionary<AgentId, BoundBoxCheckResult> m_PlayersBarrierDistance = new Dictionary<AgentId, BoundBoxCheckResult>();

	protected Dictionary<GameObject, Velocity> m_BarriersVelocity = new Dictionary<GameObject, Velocity>();

	protected ShockWave m_ShockWaveSystem = null;

	protected const float s_WindBurstingCounterGap = 0.1f;

	protected float m_WindBurstingCounterGap = 0.1f;

	protected const float s_WindBarrierCounterGap = 0.02f;

	protected float m_WindBarrierCounterGap = 0.02f;

	protected ShockWave ShockWaveSystem
	{
		get
		{
			if (m_ShockWaveSystem == null)
			{
				m_ShockWaveSystem = UnityEngine.Object.FindObjectOfType<ShockWave>();
			}
			return m_ShockWaveSystem;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		foreach (KeyValuePair<AgentId, IPlayerContext> playerContext in m_PlayerContexts)
		{
			IPlayerContext value = playerContext.Value;
			PlayerAgent playerAgent = value as PlayerAgent;
			playerAgent.GetDesc().StopDistanceToTarget = 0.5f;
		}
		m_CallbackAfterEnterScene = (Action<PlayerDescriptor>)Delegate.Combine(m_CallbackAfterEnterScene, new Action<PlayerDescriptor>(OnPlayerEnterScene));
		m_CallbackAfterExitScene = (Action<PlayerDescriptor>)Delegate.Combine(m_CallbackAfterExitScene, new Action<PlayerDescriptor>(OnPlayerExitScene));
	}

	protected override void Update()
	{
		base.Update();
		if (m_WindBurstingCounterGap >= 0f)
		{
			m_WindBurstingCounterGap -= Time.deltaTime;
			if (m_WindBurstingCounterGap < 0f)
			{
				m_WindBurstingCounterGap = 0.1f;
				HandleCounter_WindBarrierVelocityCalculate();
			}
		}
		if (m_WindBarrierCounterGap >= 0f)
		{
			m_WindBarrierCounterGap -= Time.deltaTime;
			if (m_WindBarrierCounterGap < 0f)
			{
				m_WindBarrierCounterGap = 0.02f;
				HandleCounter_WindBarrierDisCalculate();
			}
		}
	}

	protected void HandleCounter_WindBarrierVelocityCalculate()
	{
		DateTime dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1));
		double totalSeconds = (DateTime.Now - dateTime).TotalSeconds;
		if (!m_SceneNavTagObjs.Keys.Contains(NavMeshTag.Barrier))
		{
			return;
		}
		ZoneInfo[] array = m_SceneNavTagObjs[NavMeshTag.Barrier];
		ZoneInfo[] array2 = array;
		foreach (ZoneInfo zoneInfo in array2)
		{
			if (!m_BarriersVelocity.TryGetValue(zoneInfo.go, out var value))
			{
				value = new Velocity();
				value.val = Vector3.zero;
				value.prePos = zoneInfo.go.transform.position;
				value.timeStamp = totalSeconds;
				m_BarriersVelocity.Add(zoneInfo.go, value);
			}
			else
			{
				value.val = (zoneInfo.go.transform.position - value.prePos) / (float)(totalSeconds - value.timeStamp);
				value.prePos = zoneInfo.go.transform.position;
				value.timeStamp = totalSeconds;
			}
		}
	}

	protected void HandleCounter_WindBarrierDisCalculate()
	{
		IEnumerable<IPlayerContext> values = m_PlayerContexts.Values;
		IEnumerator<IPlayerContext> enumerator = values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			IPlayerContext current = enumerator.Current;
			List<BoundBoxCheckResult> source = GetBoundBoxResults(NavMeshTag.Barrier, current.GetPosition(), 100f).ToList();
			source = source.OrderBy((BoundBoxCheckResult a) => a.distance).ToList();
			AgentId key = new AgentId(current.GetId());
			if (!m_PlayersBarrierDistance.ContainsKey(key))
			{
				m_PlayersBarrierDistance.Add(key, source.ElementAt(0));
			}
			else
			{
				m_PlayersBarrierDistance[key] = source.ElementAt(0);
			}
		}
	}

	public override bool IsSceneReachable(PlayerAgent src, PlayerAgent target)
	{
		bool flag = ShockWaveSystem != null && ShockWaveSystem.isWindBursting;
		BoundBoxCheckResult value;
		bool flag2 = m_PlayersBarrierDistance.TryGetValue(new AgentId(src.GetId()), out value);
		BoundBoxCheckResult value2;
		bool flag3 = m_PlayersBarrierDistance.TryGetValue(new AgentId(target.GetId()), out value2);
		if (flag)
		{
			return flag2 && flag3 && value.isInSide && value.trans == value2.trans;
		}
		return true;
	}

	public override bool IsSceneReachable(PlayerAgent src, WeaponAgent target)
	{
		bool flag = ShockWaveSystem != null && ShockWaveSystem.isWindBursting;
		return !flag;
	}

	protected void OnPlayerEnterScene(PlayerDescriptor playerDesc)
	{
		playerDesc.StopDistanceToTarget = 0.5f;
	}

	protected void OnPlayerExitScene(PlayerDescriptor playerDesc)
	{
	}

	public bool IsWindBursting()
	{
		return ShockWaveSystem != null && ShockWaveSystem.isWindBursting;
	}

	public bool IsInBarrier(IPlayerContext player)
	{
		if (!m_PlayersBarrierDistance.TryGetValue(new AgentId(player.GetId()), out var value))
		{
			return false;
		}
		return value.isInSide;
	}

	public float GetBarrierDistance(IPlayerContext player)
	{
		if (!m_PlayersBarrierDistance.TryGetValue(new AgentId(player.GetId()), out var value))
		{
			return 0f;
		}
		return value.distance;
	}

	public Vector3 GetBarrierVelocity(IPlayerContext player)
	{
		if (!m_PlayersBarrierDistance.TryGetValue(new AgentId(player.GetId()), out var value))
		{
			return Vector3.zero;
		}
		if (!m_BarriersVelocity.TryGetValue(value.trans.gameObject, out var value2))
		{
			return Vector3.zero;
		}
		return value2.val;
	}

	protected new void OnDrawGizmos()
	{
	}
}
